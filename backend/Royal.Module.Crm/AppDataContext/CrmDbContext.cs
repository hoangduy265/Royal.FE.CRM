using Microsoft.EntityFrameworkCore;
using Royal.Module.Crm.Models;
using Royal.Module.Crm.Models.Views;

namespace Royal.Module.Crm.AppDataContext;

// Isolated DbContext strictly bounded to schema [crm] and read-only [directory] views
public class CrmDbContext : DbContext
{
    public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options)
    {
    }

    public DbSet<CrmCustomer> Customers => Set<CrmCustomer>();

    // Read-only Directory Views ([directory].vw_*)
    public DbSet<DirectoryUserView> DirectoryUsers => Set<DirectoryUserView>();
    public DbSet<DirectoryCompanyView> DirectoryCompanies => Set<DirectoryCompanyView>();
    public DbSet<DirectoryDepartmentView> DirectoryDepartments => Set<DirectoryDepartmentView>();
    public DbSet<DirectoryEmployeeView> DirectoryEmployees => Set<DirectoryEmployeeView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("crm");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CrmDbContext).Assembly);

        modelBuilder.Entity<DirectoryUserView>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToView("vw_Users", "directory");
        });

        modelBuilder.Entity<DirectoryCompanyView>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToView("vw_Companies", "directory");
        });

        modelBuilder.Entity<DirectoryDepartmentView>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToView("vw_Departments", "directory");
        });

        modelBuilder.Entity<DirectoryEmployeeView>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToView("vw_Employees", "directory");
        });
    }
}
