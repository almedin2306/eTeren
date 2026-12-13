using eTeren.Database;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Auth;

/// <summary>
/// Checked on every authenticated request. A session is one RefreshToken row; its id is inside the access token,
/// so a logged-out session or a deactivated user is refused at once, before the access token expires.
/// </summary>
public sealed class SessionValidator(ETerenDbContext db)
{
    public Task<bool> IsActiveAsync(int userId, int sessionId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return db.RefreshTokens.AnyAsync(
            session => session.Id == sessionId
                && session.UserId == userId
                && session.RevokedAt == null
                && session.ExpiresAt > now
                && session.User.IsActive,
            cancellationToken);
    }
}
