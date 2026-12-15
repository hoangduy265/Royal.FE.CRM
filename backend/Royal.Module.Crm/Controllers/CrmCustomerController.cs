using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Royal.Core.Abstractions.Permissions;
using Royal.Core.Abstractions.Responses;
using Royal.Module.Crm.Constants;
using Royal.Module.Crm.Contracts;
using Royal.Module.Crm.Interfaces;

namespace Royal.Module.Crm.Controllers;

// CRM Customer CRUD endpoints automatically protected by RoyalAPI Host JWT + Bitwise Permission Filter
[ApiController]
[Authorize]
[Route("api/crm/customers")]
public class CrmCustomerController : ControllerBase
{
    private readonly ICrmCustomerService _customerService;

    public CrmCustomerController(ICrmCustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    [RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Read)]
    public async Task<ActionResult<ApiResponse<PagedResult<CrmCustomerDto>>>> GetPaged(
        [FromQuery] CrmCustomerFilterRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.GetPagedAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("owners")]
    [RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Read)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CrmUserLookupDto>>>> GetOwners(
        CancellationToken cancellationToken)
    {
        var response = await _customerService.GetOwnerLookupsAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Read)]
    public async Task<ActionResult<ApiResponse<CrmCustomerDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.GetByIdAsync(id, cancellationToken);
        return response.Success ? Ok(response) : NotFound(response);
    }

    [HttpPost]
    [RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Create)]
    public async Task<ActionResult<ApiResponse<CrmCustomerDto>>> Create(
        [FromBody] CrmCustomerUpsertRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CrmCustomerDto>.Fail("Dữ liệu đầu vào không hợp lệ."));
        }

        var response = await _customerService.CreateAsync(request, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPut("{id:int}")]
    [RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Update)]
    public async Task<ActionResult<ApiResponse<CrmCustomerDto>>> Update(
        int id,
        [FromBody] CrmCustomerUpsertRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CrmCustomerDto>.Fail("Dữ liệu đầu vào không hợp lệ."));
        }

        var response = await _customerService.UpdateAsync(id, request, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:int}")]
    [RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Delete)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.DeleteAsync(id, cancellationToken);
        return response.Success ? Ok(response) : NotFound(response);
    }
}
