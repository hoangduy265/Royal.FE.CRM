using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Royal.Core.Abstractions.Modules;
using Royal.Module.Crm.Extensions;

namespace Royal.Module.Crm;

// Auto-discovered plugin entry point loaded by RoyalAPI Host
public sealed class CrmModule : IRoyalModule
{
    public string ModuleCode => "CRM";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddRoyalCrmModule(configuration);
    }
}
