using System.Security.Cryptography;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Database.Security;
using eTeren.Model.Constants;
using eTeren.Model.Exceptions;
using eTeren.Model.Options;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Services.Messaging;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace eTeren.Services.Auth;

public sealed class AuthService(
    ETerenDbContext db,
    TokenService tokenService,
    ICurrentUserService currentUser,
    IMessagePublisher publisher,
    JwtOptions jwtOptions,
    PasswordResetOptions resetOptions,
    ILogger<AuthService> logger) : IAuthService
{
    // Without 0, O, 1 and I, which are easy to confuse when the code is typed from an e-mail.
    private const string ResetCodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int ResetCodeLength = 8;

    // Stops repeated requests from filling an inbox and from invalidating a code that is being typed.
    private static readonly TimeSpan ResetCodeCooldown = TimeSpan.FromSeconds(60);

    // SQL Server error number for a duplicate value in a unique index.
    private const int UniqueIndexViolation = 2601;

    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(u => u.Username == request.Username, cancellationToken))
        {
            throw new ValidationException(nameof(request.Username), "This username is already taken. Choose another one.");
        }

        if (await db.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
        {
            throw new ValidationException(nameof(request.Email), "An account with this e-mail already exists.");
        }

        if (!await db.Cities.AnyAsync(c => c.Id == request.CityId, cancellationToken))
        {
            throw new ValidationException(nameof(request.CityId), "Select a city from the list.");
        }

        var userRole = await db.Roles.SingleAsync(r => r.Name == Roles.User, cancellationToken);
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Username = request.Username,
            Email = request.Email,
            Phone = request.Phone,
            PasswordHash = PasswordHasher.Hash(request.Password),
            CityId = request.CityId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UserRoles = [new UserRole { Role = userRole }],
        };
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: UniqueIndexViolation })
        {
            // Two registrations passed the checks above at the same moment; the unique index let only one through.
            throw new BusinessException("This username or e-mail has just been taken. Choose another one.");
        }

        logger.LogInformation("User {UserId} registered", user.Id);
        return ToResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await UsersWithRoles().SingleOrDefaultAsync(u => u.Username == request.Username, cancellationToken);
        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Incorrect username or password.");
        }

        if (!user.IsActive)
        {
            throw new ForbiddenException("Your account is deactivated. Contact the administrator.");
        }

        var refreshToken = tokenService.CreateRefreshToken();
        var now = DateTime.UtcNow;
        var session = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(refreshToken),
            CreatedAt = now,
            ExpiresAt = now.Add(jwtOptions.SessionLifetime),
        };
        db.RefreshTokens.Add(session);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("User {UserId} logged in, session {SessionId}", user.Id, session.Id);
        return CreateAuthResponse(user, session.Id, refreshToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var sessionId = currentUser.SessionId;
        var oldHash = tokenService.HashRefreshToken(request.RefreshToken);
        var newRefreshToken = tokenService.CreateRefreshToken();
        var newHash = tokenService.HashRefreshToken(newRefreshToken);
        var now = DateTime.UtcNow;
        var newExpiry = now.Add(jwtOptions.SessionLifetime);

        // One UPDATE that also checks the old hash: if two requests use the same refresh token, only one succeeds.
        var updated = await db.RefreshTokens
            .Where(s => s.Id == sessionId && s.TokenHash == oldHash && s.RevokedAt == null && s.ExpiresAt > now)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(s => s.TokenHash, newHash).SetProperty(s => s.ExpiresAt, newExpiry),
                cancellationToken);
        if (updated == 0)
        {
            throw new UnauthorizedException("Your session has expired. Log in again.");
        }

        // Roles are read again, so a changed role is in the new access token.
        var user = await UsersWithRoles().SingleAsync(u => u.Id == userId, cancellationToken);
        return CreateAuthResponse(user, sessionId, newRefreshToken);
    }

    public async Task LogoutAsync(CancellationToken cancellationToken)
    {
        var sessionId = currentUser.SessionId;
        var now = DateTime.UtcNow;
        await db.RefreshTokens
            .Where(s => s.Id == sessionId && s.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.RevokedAt, now), cancellationToken);

        logger.LogInformation("User {UserId} logged out, session {SessionId}", currentUser.UserId, sessionId);
    }

    public async Task<MessageResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        // Checked before the user is looked up: without RabbitMQ every address gets the same error.
        await publisher.EnsureAvailableAsync(cancellationToken);

        // The same answer for every address, so the endpoint does not reveal who has an account.
        var response = new MessageResponse(
            $"If an account with this e-mail exists, a reset code has been sent. The code is valid for {resetOptions.CodeMinutes} minutes. "
            + $"You can request a new one after {ResetCodeCooldown.TotalSeconds} seconds.");

        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == request.Email && u.IsActive, cancellationToken);
        if (user is null)
        {
            logger.LogInformation("Password reset requested for an address without an active account");
            return response;
        }

        var now = DateTime.UtcNow;
        var cooldownStart = now - ResetCodeCooldown;
        if (await db.PasswordResetTokens.AnyAsync(
            t => t.UserId == user.Id && t.UsedAt == null && t.CreatedAt > cooldownStart, cancellationToken))
        {
            logger.LogInformation("Password reset for user {UserId} requested again too soon; no new code sent", user.Id);
            return response;
        }

        var code = RandomNumberGenerator.GetString(ResetCodeAlphabet, ResetCodeLength);

        // If the message cannot be published the new code is rolled back, so the previous one stays valid.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.PasswordResetTokens.Add(new PasswordResetToken
        {
            UserId = user.Id,
            CodeHash = PasswordHasher.Hash(code),
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(resetOptions.CodeMinutes),
        });
        await db.SaveChangesAsync(cancellationToken);
        await publisher.PublishAsync(QueueNames.EmailRequested,
            PasswordResetEmail.Create(user.Email, user.FirstName, code, resetOptions.CodeMinutes), cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        // Only the newest code counts, so a new request makes every older code invalid.
        var resetToken = await db.PasswordResetTokens
            .Include(t => t.User)
            .Where(t => t.User.Email == request.Email && t.User.IsActive)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(cancellationToken);
        var now = DateTime.UtcNow;
        if (resetToken is null || resetToken.UsedAt is not null || resetToken.ExpiresAt <= now
            || !PasswordHasher.Verify(request.Code.ToUpperInvariant(), resetToken.CodeHash))
        {
            throw InvalidResetCode();
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Marks the code as used only if it still is not: of two parallel requests with one code, one succeeds.
        var claimed = await db.PasswordResetTokens
            .Where(t => t.Id == resetToken.Id && t.UsedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.UsedAt, now), cancellationToken);
        if (claimed == 0)
        {
            throw InvalidResetCode();
        }

        resetToken.User.PasswordHash = PasswordHasher.Hash(request.NewPassword);
        await db.SaveChangesAsync(cancellationToken);
        await db.RefreshTokens
            .Where(s => s.UserId == resetToken.UserId && s.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.RevokedAt, now), cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("User {UserId} reset the password; all sessions revoked", resetToken.UserId);
        return new MessageResponse("Your password has been changed. Log in with the new password.");
    }

    private static ValidationException InvalidResetCode() => new(nameof(ResetPasswordRequest.Code),
        "The code is incorrect or has expired. Check it or request a new one.");

    private IQueryable<User> UsersWithRoles() =>
        db.Users.AsNoTracking().Include(u => u.UserRoles).ThenInclude(r => r.Role);

    private AuthResponse CreateAuthResponse(User user, int sessionId, string refreshToken)
    {
        var userResponse = ToResponse(user);
        var accessToken = tokenService.CreateAccessToken(user.Id, sessionId, userResponse.Roles);
        return new AuthResponse(accessToken, refreshToken, userResponse);
    }

    private static UserResponse ToResponse(User user) => new(user.Id, user.FirstName, user.LastName, user.Username,
        user.Email, user.UserRoles.Select(r => r.Role.Name).ToList());
}
