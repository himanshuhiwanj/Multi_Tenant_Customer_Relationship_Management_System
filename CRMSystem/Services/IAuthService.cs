using CRMSystem.Models.DTOs;

namespace CRMSystem.Services;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
