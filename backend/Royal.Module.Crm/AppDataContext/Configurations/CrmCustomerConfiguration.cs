using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Royal.Module.Crm.Models;

namespace Royal.Module.Crm.AppDataContext.Configurations;

// Configures [crm].[CRM_Customers] with filtered indexes for soft-delete & multi-company hot paths
public class CrmCustomerConfiguration : IEntityTypeConfiguration<CrmCustomer>
{
    public void Configure(EntityTypeBuilder<CrmCustomer> builder)
    {
        builder.ToTable("CRM_Customers", "crm");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Organization).HasMaxLength(250);
        builder.Property(x => x.Phone).HasMaxLength(32);
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Stage).HasMaxLength(32).HasDefaultValue("LEAD").IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(1000);

        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasDatabaseName("UX_CRM_Customers_Company_Code_Active")
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => new { x.CompanyId, x.Stage, x.IsActive, x.CreatedAt })
            .HasDatabaseName("IX_CRM_Customers_Company_Stage_CreatedAt")
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.OwnerUserId)
            .HasDatabaseName("IX_CRM_Customers_OwnerUserId")
            .HasFilter("[IsDeleted] = 0");
    }
}
