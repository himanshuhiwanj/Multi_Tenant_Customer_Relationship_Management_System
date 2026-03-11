namespace CRMSystem.Services;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int GetTenantId()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context is null) return 0;

        if (context.Items.TryGetValue("TenantId", out var tenantId) && tenantId is int id)
            return id;

        return 0;
    }
}
