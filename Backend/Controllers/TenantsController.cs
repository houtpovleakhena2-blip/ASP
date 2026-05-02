using Backend.Models;
using Backend.Responses;
using Backend.Services.Tenant;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TenantResponse>>>> GetAll(CancellationToken cancellationToken)
    {
        var tenants = await _tenantService.GetAllAsync(cancellationToken);

        return Ok(new ApiResponse<IReadOnlyList<TenantResponse>>
        {
            Success = true,
            Message = "Tenants retrieved successfully.",
            Data = tenants
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TenantResponse>>> GetById(int id, CancellationToken cancellationToken)
    {
        var tenant = await _tenantService.GetByIdAsync(id, cancellationToken);

        return Ok(new ApiResponse<TenantResponse>
        {
            Success = true,
            Message = "Tenant retrieved successfully.",
            Data = tenant
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TenantResponse>>> Create([FromBody] TenantRequest request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = tenant.Id }, new ApiResponse<TenantResponse>
        {
            Success = true,
            Message = "Tenant created successfully.",
            Data = tenant
        });
    }
}
