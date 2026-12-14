using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;

namespace UniChristBackend.Services;

// The same current-account check protects both cookie and bearer identities.
public sealed class CurrentAccountValidator(UniChristDbContext db, ILogger<CurrentAccountValidator> logger)
{
    public async Task<bool> IsCurrentAsync(ClaimsPrincipal principal, CancellationToken ct)
    {
        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) || id <= 0)
            return false;
        var claimedRole = principal.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(claimedRole)) return false;
        try
        {
            var actualRole = await db.Users.AsNoTracking()
                .Where(u => u.UserId == id && u.IsActive && u.Role != null)
                .Select(u => u.Role!.RoleName).SingleOrDefaultAsync(ct);
            return string.Equals(actualRole, claimedRole, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("Account validation unavailable: {ErrorType}", ex.GetType().Name);
            return false; // Fail closed; never authorize on stale claims during a database failure.
        }
    }
}

// Bearer authentication is evaluated by endpoint authorization, not the default cookie middleware.
public sealed class CurrentAccountAuthorizationHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _default = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Succeeded && context.User.Identity?.IsAuthenticated == true)
        {
            context.Response.Headers.CacheControl = "no-store, private";
            if (policy.AuthenticationSchemes.Contains(BearerTokenDefaults.AuthenticationScheme))
            {
                var validator = context.RequestServices.GetRequiredService<CurrentAccountValidator>();
                if (!await validator.IsCurrentAsync(context.User, context.RequestAborted))
                {
                    await _default.HandleAsync(next, context, policy, PolicyAuthorizationResult.Challenge());
                    return;
                }
            }
        }
        await _default.HandleAsync(next, context, policy, authorizeResult);
    }
}
