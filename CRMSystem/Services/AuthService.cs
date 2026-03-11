using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CRMSystem.Data;
using CRMSystem.Models;
using CRMSystem.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CRMSystem.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<string> RegisterAsync(RegisterRequest request)
    {
        // Verify tenant exists
        var tenant = await _db.Tenants.FindAsync(request.TenantId)
            ?? throw new Exception($"Tenant with Id {request.TenantId} not found.");

        // Check email uniqueness within tenant (bypass global filter for this check)
        var exists = await _db.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Email == request.Email && u.TenantId == request.TenantId);

        if (exists)
            throw new Exception("A user with this email already exists in this tenant.");

        var user = new User
        {
            Name     = request.Name,
            Email    = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            TenantId = request.TenantId,
            Role     = request.Role
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return "User registered successfully.";
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // Must bypass global filter because we don't have a tenant yet
        var user = await _db.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == request.Email)
            ?? throw new Exception("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new Exception("Invalid email or password.");

        var token = GenerateJwtToken(user);

        return new LoginResponse(token, user.Name, user.Email, user.Role, user.TenantId);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secret      = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured.");
        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
            new Claim("userId",                      user.Id.ToString()),
            new Claim("tenantId",                    user.TenantId.ToString()),
            new Claim(ClaimTypes.Role,               user.Role),
            new Claim(ClaimTypes.Email,              user.Email),
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString())
        };

        var expiryDays = int.TryParse(jwtSettings["ExpiryDays"], out var d) ? d : 7;

        var token = new JwtSecurityToken(
            issuer:             jwtSettings["Issuer"],
            audience:           jwtSettings["Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddDays(expiryDays),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
