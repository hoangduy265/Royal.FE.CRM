using Royal.Core.Abstractions.Responses;
using Royal.Module.Crm.Contracts;

namespace Royal.Module.Crm.Interfaces;

public interface ICrmCustomerService
{
    Task<ApiResponse<PagedResult<CrmCustomerDto>>> GetPagedAsync(
        CrmCustomerFilterRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<CrmCustomerDto>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<CrmCustomerDto>> CreateAsync(
        CrmCustomerUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<CrmCustomerDto>> UpdateAsync(
        int id,
        CrmCustomerUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<bool>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<IReadOnlyList<CrmUserLookupDto>>> GetOwnerLookupsAsync(
        CancellationToken cancellationToken = default);
}
