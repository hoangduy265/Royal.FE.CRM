using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Royal.Core.Abstractions.Context;
using Royal.Core.Abstractions.Responses;
using Royal.Module.Crm.AppDataContext;
using Royal.Module.Crm.Constants;
using Royal.Module.Crm.Contracts;
using Royal.Module.Crm.Interfaces;
using Royal.Module.Crm.Models;

namespace Royal.Module.Crm.Services;

// Implements CRM Customer operations adhering to Zero N+1, SQL Pushdown, AsNoTracking, and Safe Upsert (Anti-2627)
public class CrmCustomerService : ICrmCustomerService
{
    private readonly IDbContextFactory<CrmDbContext> _dbFactory;
    private readonly IRoyalCurrentUserContext _currentUser;
    private readonly ILogger<CrmCustomerService> _logger;

    public CrmCustomerService(
        IDbContextFactory<CrmDbContext> dbFactory,
        IRoyalCurrentUserContext currentUser,
        ILogger<CrmCustomerService> logger)
    {
        _dbFactory = dbFactory;
        _currentUser = currentUser;
        _logger = logger;
    }

    private int ResolveRequiredCompanyId() => _currentUser.CompanyId is > 0 ? _currentUser.CompanyId.Value : 1;

    public async Task<ApiResponse<PagedResult<CrmCustomerDto>>> GetPagedAsync(
        CrmCustomerFilterRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var companyId = ResolveRequiredCompanyId();
            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
            var pageSize = request.PageSize is < 1 or > 200 ? 20 : request.PageSize;

            await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

            var baseQuery = db.Customers
                .AsNoTracking()
                .Where(c => !c.IsDeleted && c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var kw = request.Keyword.Trim();
                baseQuery = baseQuery.Where(c =>
                    c.Code.Contains(kw) ||
                    c.FullName.Contains(kw) ||
                    (c.Organization != null && c.Organization.Contains(kw)) ||
                    (c.Phone != null && c.Phone.Contains(kw)) ||
                    (c.Email != null && c.Email.Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(request.Stage))
            {
                var stg = request.Stage.Trim().ToUpperInvariant();
                baseQuery = baseQuery.Where(c => c.Stage == stg);
            }

            if (request.IsActive.HasValue)
            {
                baseQuery = baseQuery.Where(c => c.IsActive == request.IsActive.Value);
            }

            var totalCount = await baseQuery.CountAsync(cancellationToken);

            // Single SQL LEFT JOIN projection with [directory].[vw_Users] (Zero N+1)
            var items = await (
                from c in baseQuery.OrderByDescending(x => x.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                join u in db.DirectoryUsers.AsNoTracking() on c.OwnerUserId equals u.Id into userJoin
                from owner in userJoin.DefaultIfEmpty()
                select new CrmCustomerDto
                {
                    Id = c.Id,
                    CompanyId = c.CompanyId,
                    Code = c.Code,
                    FullName = c.FullName,
                    Organization = c.Organization,
                    Phone = c.Phone,
                    Email = c.Email,
                    Stage = c.Stage,
                    OwnerUserId = c.OwnerUserId,
                    OwnerFullName = owner != null ? (owner.FullName ?? owner.UserName) : null,
                    Notes = c.Notes,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                }
            ).ToListAsync(cancellationToken);

            return ApiResponse<PagedResult<CrmCustomerDto>>.Ok(new PagedResult<CrmCustomerDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to query paged CRM customers.");
            return ApiResponse<PagedResult<CrmCustomerDto>>.Fail("Không thể tải danh sách khách hàng.");
        }
    }

    public async Task<ApiResponse<CrmCustomerDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var companyId = ResolveRequiredCompanyId();
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var item = await (
            from c in db.Customers.AsNoTracking()
            where c.Id == id && !c.IsDeleted && c.CompanyId == companyId
            join u in db.DirectoryUsers.AsNoTracking() on c.OwnerUserId equals u.Id into userJoin
            from owner in userJoin.DefaultIfEmpty()
            select new CrmCustomerDto
            {
                Id = c.Id,
                CompanyId = c.CompanyId,
                Code = c.Code,
                FullName = c.FullName,
                Organization = c.Organization,
                Phone = c.Phone,
                Email = c.Email,
                Stage = c.Stage,
                OwnerUserId = c.OwnerUserId,
                OwnerFullName = owner != null ? (owner.FullName ?? owner.UserName) : null,
                Notes = c.Notes,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            }
        ).FirstOrDefaultAsync(cancellationToken);

        return item is null
            ? ApiResponse<CrmCustomerDto>.Fail("Không tìm thấy khách hàng trong công ty hiện tại.")
            : ApiResponse<CrmCustomerDto>.Ok(item);
    }

    public async Task<ApiResponse<CrmCustomerDto>> CreateAsync(
        CrmCustomerUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var companyId = ResolveRequiredCompanyId();
        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var normalizedStage = NormalizeStage(request.Stage);

        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        // Safe Upsert (Anti-2627): Verify Local ChangeTracker + DB prior to Insert
        var duplicateExists =
            db.Customers.Local.Any(x => !x.IsDeleted && x.CompanyId == companyId && x.Code == normalizedCode) ||
            await db.Customers.AsNoTracking()
                .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Code == normalizedCode, cancellationToken);

        if (duplicateExists)
        {
            return ApiResponse<CrmCustomerDto>.Fail($"Mã khách hàng '{normalizedCode}' đã tồn tại trong công ty.");
        }

        var entity = new CrmCustomer
        {
            CompanyId = companyId,
            DepartmentId = _currentUser.DepartmentId,
            Code = normalizedCode,
            FullName = request.FullName.Trim(),
            Organization = request.Organization?.Trim(),
            Phone = request.Phone?.Trim(),
            Email = request.Email?.Trim(),
            Stage = normalizedStage,
            OwnerUserId = request.OwnerUserId,
            Notes = request.Notes?.Trim(),
            IsActive = request.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        db.Customers.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<ApiResponse<CrmCustomerDto>> UpdateAsync(
        int id,
        CrmCustomerUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var companyId = ResolveRequiredCompanyId();
        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var normalizedStage = NormalizeStage(request.Stage);

        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.Customers.Local.FirstOrDefault(x => x.Id == id && !x.IsDeleted && x.CompanyId == companyId)
            ?? await db.Customers.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && x.CompanyId == companyId, cancellationToken);

        if (entity is null)
        {
            return ApiResponse<CrmCustomerDto>.Fail("Không tìm thấy khách hàng để cập nhật.");
        }

        var codeConflict = await db.Customers.AsNoTracking()
            .AnyAsync(x => x.Id != id && !x.IsDeleted && x.CompanyId == companyId && x.Code == normalizedCode, cancellationToken);

        if (codeConflict)
        {
            return ApiResponse<CrmCustomerDto>.Fail($"Mã khách hàng '{normalizedCode}' đã được sử dụng bởi hồ sơ khác.");
        }

        entity.Code = normalizedCode;
        entity.FullName = request.FullName.Trim();
        entity.Organization = request.Organization?.Trim();
        entity.Phone = request.Phone?.Trim();
        entity.Email = request.Email?.Trim();
        entity.Stage = normalizedStage;
        entity.OwnerUserId = request.OwnerUserId;
        entity.Notes = request.Notes?.Trim();
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = _currentUser.UserId;

        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var companyId = ResolveRequiredCompanyId();
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var entity = await db.Customers
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && x.CompanyId == companyId, cancellationToken);

        if (entity is null)
        {
            return ApiResponse<bool>.Fail("Không tìm thấy khách hàng cần xóa.");
        }

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = _currentUser.UserId;
        await db.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Ok(true, "Đã xóa khách hàng thành công.");
    }

    public async Task<ApiResponse<IReadOnlyList<CrmUserLookupDto>>> GetOwnerLookupsAsync(
        CancellationToken cancellationToken = default)
    {
        var companyId = ResolveRequiredCompanyId();
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var users = await db.DirectoryUsers
            .AsNoTracking()
            .Where(u => u.IsActive && (u.CompanyId == null || u.CompanyId == companyId))
            .OrderBy(u => u.FullName)
            .Select(u => new CrmUserLookupDto
            {
                Id = u.Id,
                Label = !string.IsNullOrWhiteSpace(u.FullName) ? $"{u.FullName} ({u.UserName})" : (u.UserName ?? $"User #{u.Id}"),
                WorkEmail = u.WorkEmail
            })
            .Take(200)
            .ToListAsync(cancellationToken);

        return ApiResponse<IReadOnlyList<CrmUserLookupDto>>.Ok(users);
    }

    private static string NormalizeStage(string? rawStage)
    {
        var candidate = string.IsNullOrWhiteSpace(rawStage) ? CrmCustomerStages.Lead : rawStage.Trim().ToUpperInvariant();
        return CrmCustomerStages.Allowed.Contains(candidate) ? candidate : CrmCustomerStages.Lead;
    }
}
