using eTeren.API.Errors;
using eTeren.Model.Constants;
using eTeren.Model.Options;
using eTeren.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace eTeren.API.Auth;

public static class AuthenticationSetup
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, JwtOptions jwtOptions)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => Configure(options, jwtOptions, validateLifetime: true))
            .AddJwtBearer(AuthSchemes.ExpiredAccessToken, options => Configure(options, jwtOptions, validateLifetime: false));

        // An endpoint without any authorization attribute still requires a logged-in user.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    private static void Configure(JwtBearerOptions options, JwtOptions jwtOptions, bool validateLifetime)
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = TokenService.CreateValidationParameters(jwtOptions, validateLifetime);
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = CheckSessionAsync,
            OnChallenge = WriteUnauthorizedAsync,
            OnForbidden = context => context.HttpContext.WriteErrorAsync(StatusCodes.Status403Forbidden,
                "You do not have permission for this action."),
        };
    }

    private static async Task CheckSessionAsync(TokenValidatedContext context)
    {
        var userId = context.Principal.GetIntClaim(AppClaims.UserId);
        var sessionId = context.Principal.GetIntClaim(AppClaims.SessionId);
        var sessions = context.HttpContext.RequestServices.GetRequiredService<SessionValidator>();
        if (userId is null || sessionId is null
            || !await sessions.IsActiveAsync(userId.Value, sessionId.Value, context.HttpContext.RequestAborted))
        {
            context.Fail("The session is revoked or expired, or the user is deactivated.");
        }
    }

    private static Task WriteUnauthorizedAsync(JwtBearerChallengeContext context)
    {
        // Replaces the default empty 401 with the standard error body.
        context.HandleResponse();
        context.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;
        return context.HttpContext.WriteErrorAsync(StatusCodes.Status401Unauthorized,
            "You are not logged in or your session has expired. Log in again.");
    }
}
