using System.Text;
using CRMSystem.Data;
using CRMSystem.Models;
using CRMSystem.Middleware;
using CRMSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ────────────────────────────────────────────────────────────────

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger with JWT Bearer input
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title   = "Multi-Tenant CRM API",
        Version = "v1",
        Description = "A Multi-Tenant CRM System with JWT authentication and EF Core global query filters."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter your JWT token here. Example: eyJhbGciOi..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// HTTP Context Accessor (needed by TenantService)
builder.Services.AddHttpContextAccessor();

// Tenant Service (Scoped so it reads the current request's HttpContext)
builder.Services.AddScoped<ITenantService, TenantService>();

// Application DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Business Services
builder.Services.AddScoped<IAuthService,     AuthService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// ─── JWT Authentication ───────────────────────────────────────────────────────

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey   = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer          = true,
        ValidIssuer             = jwtSettings["Issuer"],
        ValidateAudience        = true,
        ValidAudience           = jwtSettings["Audience"],
        ValidateLifetime        = true,
        ClockSkew               = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ─── CORS ─────────────────────────────────────────────────────────────────────

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// ─── App Pipeline ─────────────────────────────────────────────────────────────

var app = builder.Build();

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    if (!db.Tenants.Any())
    {
        var adminTenant = new Tenant
        {
            CompanyName = "Admin Company",
            Domain      = "admin.crm.com",
            CreatedDate = DateTime.UtcNow
        };
        db.Tenants.Add(adminTenant);
        db.SaveChanges();

        var adminUser = new User
        {
            Name         = "Admin",
            Email        = "admin@crm.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            TenantId     = adminTenant.Id,
            Role         = "Admin"
        };
        db.Users.Add(adminUser);
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Multi-Tenant CRM v1"));
}

// app.UseHttpsRedirection();
app.UseCors();

// TenantMiddleware must run BEFORE authentication so TenantId is available
app.UseMiddleware<TenantMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
