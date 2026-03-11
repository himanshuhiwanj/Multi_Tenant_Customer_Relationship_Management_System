namespace CRMClient.Models;

public class Tenant
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int TenantId { get; set; }
    public string Role { get; set; } = "Employee";
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int TenantId { get; set; }
}

public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, string Name, string Email, string Role, int TenantId);
public record RegisterRequest(string Name, string Email, string Password, int TenantId, string Role = "Employee");
public record CreateTenantRequest(string CompanyName, string Domain);
public record CreateCustomerRequest(string Name, string Email, string Phone, string Address);
public record UpdateCustomerRequest(string Name, string Email, string Phone, string Address);
