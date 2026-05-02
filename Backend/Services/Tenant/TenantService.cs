using Backend.Exceptions;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Tenant;

public class TenantService : ITenantService
{
    private readonly AppDbContext _context;

    public TenantService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TenantResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new TenantResponse
            {
                Id = x.Id,
                Name = x.Name,
                Domain = x.Domain,
                Email = x.Email,
                Phone = x.Phone,
                IsActive = x.IsActive,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<TenantResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (tenant is null)
        {
            throw new NotFoundException("Tenant not found");
        }

        return Map(tenant);
    }

    public async Task<TenantResponse> CreateAsync(TenantRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedDomain = request.Domain.Trim().ToLowerInvariant();

        var exists = await _context.Tenants
            .AnyAsync(x => x.Domain.ToLower() == normalizedDomain, cancellationToken);

        if (exists)
        {
            throw new BadRequestException("Domain already exists");
        }

        var tenant = new Models.Tenant
        {
            Name = request.Name.Trim(),
            Domain = normalizedDomain,
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            IsActive = true
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync(cancellationToken);

        return Map(tenant);
    }

    private static TenantResponse Map(Models.Tenant tenant)
    {
        return new TenantResponse
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Domain = tenant.Domain,
            Email = tenant.Email,
            Phone = tenant.Phone,
            IsActive = tenant.IsActive,
            CreatedAtUtc = tenant.CreatedAtUtc
        };
    }
}
