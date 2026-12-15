using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Royal.Core.Abstractions.Context;

namespace Royal.Module.Crm.DevHost.Services;

// Simulated authenticated user & company context for local F5 development (not shipped to production)
public sealed class DevMockCurrentUserContext : IRoyalCurrentUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DevMockCurrentUserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId =>
        int.TryParse(Environment.GetEnvironmentVariable("DEV_MOCK_USER_ID"), out var id) && id > 0 ? id : 1;

    public string? UserName =>
        Environment.GetEnvironmentVariable("DEV_MOCK_USERNAME") ?? "crm.dev";

    public int? CompanyId
    {
        get
        {
            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Company-Id"].ToString();
            if (int.TryParse(header, out var hId) && hId > 0)
            {
                return hId;
            }
            return int.TryParse(Environment.GetEnvironmentVariable("DEV_MOCK_COMPANY_ID"), out var envId) && envId > 0
                ? envId
                : 1;
        }
    }

    public int? DepartmentId =>
        int.TryParse(Environment.GetEnvironmentVariable("DEV_MOCK_DEPARTMENT_ID"), out var dId) && dId > 0 ? dId : 1;

    public bool IsSuperAdmin => false;
}

// Auto-authenticates requests in DevHost so [Authorize] controllers work seamlessly in local Swagger/Sandbox
public sealed class DevMockAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public DevMockAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var userId = Environment.GetEnvironmentVariable("DEV_MOCK_USER_ID") ?? "1";
        var userName = Environment.GetEnvironmentVariable("DEV_MOCK_USERNAME") ?? "crm.dev";
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, userName),
        };
        var identity = new ClaimsIdentity(claims, "DevSandbox");
        var principal = new ClaimsPrincipal(identity);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, "DevSandbox")));
    }
}
