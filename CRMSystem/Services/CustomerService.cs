using CRMSystem.Data;
using CRMSystem.Models;
using CRMSystem.Models.DTOs;
using CRMSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _db;
    private readonly ITenantService _tenantService;

    public CustomerService(ApplicationDbContext db, ITenantService tenantService)
    {
        _db = db;
        _tenantService = tenantService;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        // Global query filter automatically applies TenantId
        return await _db.Customers.ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Customer> CreateAsync(CreateCustomerRequest request)
    {
        var tenantId = _tenantService.GetTenantId();
        if (tenantId == 0) throw new Exception("Tenant context is missing.");

        var customer = new Customer
        {
            Name     = request.Name,
            Email    = request.Email,
            Phone    = request.Phone,
            Address  = request.Address,
            TenantId = tenantId
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer?> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return null;

        customer.Name    = request.Name;
        customer.Email   = request.Email;
        customer.Phone   = request.Phone;
        customer.Address = request.Address;

        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return false;

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
        return true;
    }
}
