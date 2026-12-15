namespace Royal.Module.Crm.Models.Views;

// Read-only projection mapped to [directory].[vw_Users] (Ownership Chaining - Zero sensitive columns)
public class DirectoryUserView
{
    public int Id { get; set; }
    public string? UserName { get; set; }
    public string? FullName { get; set; }
    public string? WorkEmail { get; set; }
    public string? Avatar { get; set; }
    public int? CompanyId { get; set; }
    public int? DepartmentId { get; set; }
    public int? EmployeeId { get; set; }
    public bool IsActive { get; set; }
}

// Read-only projection mapped to [directory].[vw_Companies]
public class DirectoryCompanyView
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? BranchCode { get; set; }
    public string? Name { get; set; }
    public bool IsActive { get; set; }
}

// Read-only projection mapped to [directory].[vw_Departments]
public class DirectoryDepartmentView
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? CodeBravo { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BranchId { get; set; }
}

// Read-only projection mapped to [directory].[vw_Employees]
public class DirectoryEmployeeView
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? FullName { get; set; }
    public int? CompanyId { get; set; }
    public int? DepartmentId { get; set; }
    public string? Email { get; set; }
    public byte? Status { get; set; }
}
