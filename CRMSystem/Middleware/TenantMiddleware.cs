using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CRMSystem.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public TenantMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next          = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();

        if (authHeader is not null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader["Bearer ".Length..].Trim();
            ExtractTenantFromToken(context, token);
        }

        await _next(context);
    }

    private void ExtractTenantFromToken(HttpContext context, string token)
    {
        try
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secret      = jwtSettings["Secret"];
            if (string.IsNullOrEmpty(secret)) return;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key          = Encoding.UTF8.GetBytes(secret);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey        = new SymmetricSecurityKey(key),
                ValidateIssuer          = true,
                ValidIssuer             = jwtSettings["Issuer"],
                ValidateAudience        = true,
                ValidAudience           = jwtSettings["Audience"],
                ValidateLifetime        = true,
                ClockSkew               = TimeSpan.Zero
            }, out var validatedToken);

            if (validatedToken is JwtSecurityToken jwt)
            {
                var tenantClaim = jwt.Claims.FirstOrDefault(c => c.Type == "tenantId");
                if (tenantClaim is not null && int.TryParse(tenantClaim.Value, out var tenantId))
                {
                    context.Items["TenantId"] = tenantId;
                }
            }
        }
        catch
        {
            // Invalid token — TenantId stays unset; endpoint auth will reject the request
        }
    }
}
