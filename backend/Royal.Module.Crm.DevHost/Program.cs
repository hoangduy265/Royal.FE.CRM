using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Royal.Core.Abstractions.Context;
using Royal.Module.Crm;
using Royal.Module.Crm.AppDataContext;
using Royal.Module.Crm.DevHost.Services;
using Royal.Module.Crm.Models;
using Royal.Module.Crm.Models.Views;

// Load .env from Royal.FE.CRM root if present
var rootEnv = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env"));
if (File.Exists(rootEnv))
{
    DotNetEnv.Env.Load(rootEnv);
}

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5310");

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IRoyalCurrentUserContext, DevMockCurrentUserContext>();

builder.Services.AddAuthentication("DevSandbox")
    .AddScheme<AuthenticationSchemeOptions, DevMockAuthHandler>("DevSandbox", null);
builder.Services.AddAuthorization();

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p => p
        .WithOrigins("http://localhost:4310", "http://localhost:4300")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

builder.Services.AddControllers()
    .AddApplicationPart(typeof(CrmModule).Assembly)
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

new CrmModule().RegisterServices(builder.Services, builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed demo InMemory data ONLY when CRM_SQL_CONNECTION_STRING is blank
if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CRM_SQL_CONNECTION_STRING")))
{
    using var scope = app.Services.CreateScope();
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<CrmDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    if (!await db.DirectoryUsers.AnyAsync())
    {
        db.DirectoryUsers.AddRange(
            new DirectoryUserView { Id = 1, UserName = "duy.hq", FullName = "Hoàng Quốc Duy", WorkEmail = "duy.hq@royalgroup.vn", CompanyId = 1, IsActive = true },
            new DirectoryUserView { Id = 2, UserName = "lan.nt", FullName = "Nguyễn Thị Lan", WorkEmail = "lan.nt@royalgroup.vn", CompanyId = 1, IsActive = true }
        );
        db.Customers.AddRange(
            new CrmCustomer { CompanyId = 1, Code = "CUS-001", FullName = "Nguyễn Minh Hoàng", Organization = "Công ty CP Hoàng Gia", Phone = "0909123456", Email = "hoang.nm@example.vn", Stage = "QUALIFIED", OwnerUserId = 1, IsActive = true },
            new CrmCustomer { CompanyId = 1, Code = "CUS-002", FullName = "Trần Thu Hà", Organization = "Tập đoàn Á Châu", Phone = "0912345678", Email = "ha.tt@example.vn", Stage = "PROPOSAL", OwnerUserId = 2, IsActive = true }
        );
        await db.SaveChangesAsync();
    }
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
