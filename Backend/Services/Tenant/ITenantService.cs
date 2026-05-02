using Backend.Models;

namespace Backend.Services.Tenant;

public interface ITenantService
{
    Task<IReadOnlyList<TenantResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TenantResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TenantResponse> CreateAsync(TenantRequest request, CancellationToken cancellationToken = default);
}
