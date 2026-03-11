namespace CRMSystem.Models.DTOs;

// Auth DTOs
public record RegisterRequest(
    string Name,
    string Email,
    string Password,
    int TenantId,
    string Role = "Employee"
);

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, string Name, string Email, string Role, int TenantId);

// Tenant DTOs
public record CreateTenantRequest(string CompanyName, string Domain);
public record UpdateTenantRequest(string CompanyName, string Domain);

// Customer DTOs
public record CreateCustomerRequest(
    string Name,
    string Email,
    string Phone,
    string Address
);

public record UpdateCustomerRequest(
    string Name,
    string Email,
    string Phone,
    string Address
);
