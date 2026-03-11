using CRMSystem.Models;
using CRMSystem.Models.DTOs;

namespace CRMSystem.Services;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> CreateAsync(CreateCustomerRequest request);
    Task<Customer?> UpdateAsync(int id, UpdateCustomerRequest request);
    Task<bool> DeleteAsync(int id);
}
