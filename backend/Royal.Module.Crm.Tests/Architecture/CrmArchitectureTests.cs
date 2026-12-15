using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Royal.Core.Abstractions.Permissions;
using Royal.Core.Abstractions.Responses;
using Royal.Module.Crm.AppDataContext;
using Xunit;

namespace Royal.Module.Crm.Tests.Architecture;

// Hard Architectural Gates enforcing [crm] Schema Isolation, [RequireMenuPermission], and ApiResponse<T>
public class CrmArchitectureTests
{
    private static readonly Assembly CrmAssembly = typeof(CrmModule).Assembly;

    [Fact]
    public void All_Writable_Table_Entities_Must_Belong_To_Crm_Schema_With_CRM_Prefix()
    {
        var options = new DbContextOptionsBuilder<CrmDbContext>()
            .UseSqlServer("Server=localhost;Database=RoyalCrm_ModelVerify;Trusted_Connection=True;Encrypt=False")
            .Options;

        using var db = new CrmDbContext(options);
        var tableEntities = db.Model.GetEntityTypes()
            .Where(e => !e.IsOwned() && e.GetViewName() == null)
            .ToList();

        Assert.NotEmpty(tableEntities);

        var violations = new List<string>();
        foreach (var entity in tableEntities)
        {
            var schema = entity.GetSchema();
            var tableName = entity.GetTableName() ?? string.Empty;

            if (!string.Equals(schema, "crm", StringComparison.OrdinalIgnoreCase))
            {
                violations.Add($"{entity.ClrType.Name}: mapped to schema '{schema ?? "<null>"}' instead of 'crm'.");
            }

            if (!tableName.StartsWith("CRM_", StringComparison.Ordinal))
            {
                violations.Add($"{entity.ClrType.Name}: table '{tableName}' must start with 'CRM_'.");
            }

            // Ensure no physical Foreign Key points outside [crm]
            foreach (var fk in entity.GetForeignKeys())
            {
                var principalSchema = fk.PrincipalEntityType.GetViewSchema() ?? fk.PrincipalEntityType.GetSchema();
                if (!string.Equals(principalSchema, "crm", StringComparison.OrdinalIgnoreCase))
                {
                    violations.Add($"{entity.ClrType.Name}: forbidden cross-schema FK to '{principalSchema}.{fk.PrincipalEntityType.ClrType.Name}'.");
                }
            }
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void All_Directory_Projections_Must_Be_Mapped_As_ReadOnly_Views_In_Directory_Schema()
    {
        var options = new DbContextOptionsBuilder<CrmDbContext>()
            .UseSqlServer("Server=localhost;Database=RoyalCrm_ModelVerify;Trusted_Connection=True;Encrypt=False")
            .Options;

        using var db = new CrmDbContext(options);
        var viewTypes = CrmAssembly.GetTypes()
            .Where(t => t.Namespace == "Royal.Module.Crm.Models.Views" && t.IsClass && !t.IsAbstract)
            .ToList();

        Assert.NotEmpty(viewTypes);

        foreach (var vt in viewTypes)
        {
            var entityType = db.Model.FindEntityType(vt);
            Assert.NotNull(entityType);
            Assert.NotNull(entityType!.GetViewName());
            Assert.Equal("directory", entityType.GetViewSchema());
        }
    }

    [Fact]
    public void All_Controller_Endpoints_Must_Have_ApiCrmRoute_RequireMenuPermission_NoAllowAnonymous_And_ApiResponse()
    {
        var controllers = CrmAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t))
            .ToList();

        Assert.NotEmpty(controllers);

        var violations = new List<string>();
        foreach (var ctrl in controllers)
        {
            if (ctrl.GetCustomAttribute<AllowAnonymousAttribute>() != null)
            {
                violations.Add($"{ctrl.Name}: [AllowAnonymous] is strictly forbidden in CRM module.");
            }

            var routeAttr = ctrl.GetCustomAttribute<RouteAttribute>();
            if (routeAttr == null || !routeAttr.Template.StartsWith("api/crm/", StringComparison.OrdinalIgnoreCase))
            {
                violations.Add($"{ctrl.Name}: route must start with 'api/crm/'.");
            }

            var ctrlPerm = ctrl.GetCustomAttribute<RequireMenuPermissionAttribute>();
            var actions = ctrl.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);

            foreach (var action in actions)
            {
                if (action.GetCustomAttribute<AllowAnonymousAttribute>() != null)
                {
                    violations.Add($"{ctrl.Name}.{action.Name}: [AllowAnonymous] is strictly forbidden.");
                }

                var actionPerm = action.GetCustomAttribute<RequireMenuPermissionAttribute>() ?? ctrlPerm;
                if (actionPerm == null)
                {
                    violations.Add($"{ctrl.Name}.{action.Name}: missing [RequireMenuPermission] attribute.");
                }

                // Unwrap Task<ActionResult<ApiResponse<T>>>
                var ret = action.ReturnType;
                if (ret.IsGenericType && ret.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    ret = ret.GetGenericArguments()[0];
                }
                if (ret.IsGenericType && ret.GetGenericTypeDefinition() == typeof(ActionResult<>))
                {
                    ret = ret.GetGenericArguments()[0];
                }
                if (!ret.IsGenericType || ret.GetGenericTypeDefinition() != typeof(ApiResponse<>))
                {
                    violations.Add($"{ctrl.Name}.{action.Name}: must return ActionResult<ApiResponse<TDto>>.");
                }
            }
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Services_Must_Not_Inject_CrmDbContext_Directly()
    {
        var services = CrmAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace == "Royal.Module.Crm.Services")
            .ToList();

        foreach (var svc in services)
        {
            foreach (var ctor in svc.GetConstructors())
            {
                var injectsRawContext = ctor.GetParameters().Any(p => p.ParameterType == typeof(CrmDbContext));
                Assert.False(injectsRawContext, $"{svc.Name} must inject IDbContextFactory<CrmDbContext> instead of raw CrmDbContext.");
            }
        }
    }
}
