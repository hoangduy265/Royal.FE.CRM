using System.ComponentModel.DataAnnotations;

namespace Royal.Module.Crm.Contracts;

public class CrmCustomerFilterRequest
{
    public string? Keyword { get; set; }
    public string? Stage { get; set; }
    public bool? IsActive { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class CrmCustomerUpsertRequest
{
    [Required(ErrorMessage = "Mã khách hàng là bắt buộc.")]
    [MaxLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Organization { get; set; }

    [MaxLength(32)]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [MaxLength(150)]
    public string? Email { get; set; }

    [Required]
    [MaxLength(32)]
    public string Stage { get; set; } = "LEAD";

    public int? OwnerUserId { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}

public class CrmCustomerDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Organization { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string Stage { get; set; } = "LEAD";
    public int? OwnerUserId { get; set; }
    public string? OwnerFullName { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CrmUserLookupDto
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? WorkEmail { get; set; }
}
