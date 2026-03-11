using CRMSystem.Data;
using CRMSystem.Models;
using CRMSystem.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize(Roles = "Admin")]
public class TenantController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TenantController(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>Get all tenants</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tenants = await _db.Tenants.ToListAsync();
        return Ok(tenants);
    }

    /// <summary>Create a new tenant</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTenantRequest request)
    {
        var tenant = new Tenant
        {
            CompanyName = request.CompanyName,
            Domain      = request.Domain,
            CreatedDate = DateTime.UtcNow
        };

        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = tenant.Id }, tenant);
    }

    /// <summary>Update a tenant</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTenantRequest request)
    {
        var tenant = await _db.Tenants.FindAsync(id);
        if (tenant is null) return NotFound(new { error = $"Tenant {id} not found." });

        tenant.CompanyName = request.CompanyName;
        tenant.Domain      = request.Domain;

        await _db.SaveChangesAsync();
        return Ok(tenant);
    }

    /// <summary>Delete a tenant</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tenant = await _db.Tenants.FindAsync(id);
        if (tenant is null) return NotFound(new { error = $"Tenant {id} not found." });

        _db.Tenants.Remove(tenant);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
