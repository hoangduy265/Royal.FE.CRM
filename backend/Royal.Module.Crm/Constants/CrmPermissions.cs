namespace Royal.Module.Crm.Constants;

// MenuCode constants matching Royal IAM registration and Frontend route.data.menuCode
public static class CrmPermissions
{
    public const string Customers = "CRM_CUSTOMER";
}

// Allowed customer lifecycle stages
public static class CrmCustomerStages
{
    public const string Lead = "LEAD";
    public const string Qualified = "QUALIFIED";
    public const string Proposal = "PROPOSAL";
    public const string Won = "WON";
    public const string Inactive = "INACTIVE";

    public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        Lead, Qualified, Proposal, Won, Inactive
    };
}
