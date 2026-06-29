using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace Listably.WebApi.Middleware;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;
    internal static readonly byte[] Key = Encoding.UTF8.GetBytes("Listably-Demo-Key-Min32Chars-Long-!!!");

    public AuthMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        if (path == "/health" || path == "/" || path.StartsWith("/css/") || path.StartsWith("/js/") || path.StartsWith("/openapi") || path.StartsWith("/scalar"))
        {
            Log.Verbose("Public path {Path} - skipping auth", path);
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        if (authHeader != null && authHeader.StartsWith("Bearer "))
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var principal = handler.ValidateToken(authHeader["Bearer ".Length..],
                    new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Key),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ClockSkew = TimeSpan.Zero
                    }, out _);
                context.User = principal;

                var role = principal.FindFirst(ClaimTypes.Role)?.Value ?? "none";
                var nameId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";
                Log.Debug("Authenticated request: path={Path}, agent={AgentId}, role={Role}", path, nameId, role);
            }
            catch
            {
                Log.Warning("Invalid JWT token on {Path}", path);
            }
        }

        if (context.User.Identity?.IsAuthenticated != true)
        {
            Log.Warning("Unauthorized request to {Path}", path);
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
            return;
        }

        context.Items["TenantId"] = context.User.FindFirst("tenant_id")?.Value ?? "00000000-0000-0000-0000-000000000001";
        context.Items["AgentId"] = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "00000000-0000-0000-0000-000000000001";

        await _next(context);
    }
}

public static class TokenService
{
    public static string GenerateToken(string agentId, string name, string tenantId, string role)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, agentId),
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Role, role),
                new Claim("tenant_id", tenantId)
            ]),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(AuthMiddleware.Key),
                SecurityAlgorithms.HmacSha256)
        });
        return handler.WriteToken(token);
    }
}
