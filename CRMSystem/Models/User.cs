namespace CRMSystem.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int TenantId { get; set; }
    public string Role { get; set; } = "Employee"; // Admin | Employee

    public Tenant Tenant { get; set; } = null!;
}
