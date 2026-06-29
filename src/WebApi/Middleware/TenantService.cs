using Serilog;

namespace Listably.WebApi.Middleware;

public interface ITenantService
{
    Guid GetCurrentTenantId();
}

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetCurrentTenantId()
    {
        var ctx = _httpContextAccessor.HttpContext;
        if (ctx?.Items["TenantId"] is string tid && Guid.TryParse(tid, out var id))
        {
            Log.Verbose("Resolved tenant {TenantId} from request context", id);
            return id;
        }
        Log.Warning("No tenant ID found in request context, returning Empty");
        return Guid.Empty;
    }
}
