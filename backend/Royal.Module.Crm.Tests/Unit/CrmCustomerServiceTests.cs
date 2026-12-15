using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Royal.Core.Abstractions.Context;
using Royal.Module.Crm.AppDataContext;
using Royal.Module.Crm.Contracts;
using Royal.Module.Crm.Models.Views;
using Royal.Module.Crm.Services;
using Xunit;

namespace Royal.Module.Crm.Tests.Unit;

public class CrmCustomerServiceTests
{
    private sealed class StubUserContext : IRoyalCurrentUserContext
    {
        public int UserId { get; init; } = 10;
        public string? UserName { get; init; } = "crm.tester";
        public int? CompanyId { get; init; } = 1;
        public int? DepartmentId { get; init; } = 2;
        public bool IsSuperAdmin => false;
    }

    private sealed class TestDbContextFactory : IDbContextFactory<CrmDbContext>
    {
        private readonly DbContextOptions<CrmDbContext> _options;
        public TestDbContextFactory(string dbName)
        {
            _options = new DbContextOptionsBuilder<CrmDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
        }
        public CrmDbContext CreateDbContext() => new(_options);
    }

    [Fact]
    public async Task Create_GetPaged_And_DuplicateSafeUpsert_Should_Enforce_CompanyIsolation()
    {
        var dbName = Guid.NewGuid().ToString("N");
        var factory = new TestDbContextFactory(dbName);

        await using (var seedDb = factory.CreateDbContext())
        {
            seedDb.DirectoryUsers.Add(new DirectoryUserView
            {
                Id = 10,
                UserName = "crm.tester",
                FullName = "Nguyễn Văn Tester",
                CompanyId = 1,
                IsActive = true
            });
            await seedDb.SaveChangesAsync();
        }

        var company1Service = new CrmCustomerService(factory, new StubUserContext { CompanyId = 1, UserId = 10 }, NullLogger<CrmCustomerService>.Instance);
        var company2Service = new CrmCustomerService(factory, new StubUserContext { CompanyId = 2, UserId = 20 }, NullLogger<CrmCustomerService>.Instance);

        var created = await company1Service.CreateAsync(new CrmCustomerUpsertRequest
        {
            Code = "cus-100",
            FullName = "Khách Hàng Công Ty 1",
            Stage = "QUALIFIED",
            OwnerUserId = 10,
            IsActive = true
        });

        Assert.True(created.Success);
        Assert.Equal("CUS-100", created.Data!.Code);
        Assert.Equal("Nguyễn Văn Tester", created.Data.OwnerFullName);

        // Safe Upsert (Anti-2627): duplicate code in same company returns friendly business error without throwing
        var duplicate = await company1Service.CreateAsync(new CrmCustomerUpsertRequest
        {
            Code = "CUS-100",
            FullName = "Trùng Mã"
        });
        Assert.False(duplicate.Success);

        // Multi-tenant isolation: Company 2 cannot see Company 1 customer
        var company2List = await company2Service.GetPagedAsync(new CrmCustomerFilterRequest());
        Assert.True(company2List.Success);
        Assert.Empty(company2List.Data!.Items);
    }
}
