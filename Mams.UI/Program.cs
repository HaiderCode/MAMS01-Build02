// Program.cs (Mams.UI)
using Mams.Core.Constants;
using Mams.Data;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;
using Mams.Service.Services;
using Mams.UI.Components;


using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
namespace Mams.UI;

public static class Program
{
    public static void Main(string[] args)
    {


        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Blazor + Razor Components
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        // EF Core DbContext
        builder.Services.AddDbContext<MamsDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MamsDbConnection")));

        // Hosted services (startup tasks)
        builder.Services.AddHostedService<DatabaseInitializerService>();

        // Authentication & Authorization
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "MAMS.Auth";
                options.LoginPath = "/login";
                options.LogoutPath = "/logout";
                options.AccessDeniedPath = "/";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                options.SlidingExpiration = true;
            });

        AuthorizationBuilder authBuilder = builder.Services.AddAuthorizationBuilder();
        foreach (var permission in PermissionsConstants.GetAll())
        {
            authBuilder.AddPolicy(permission, policy =>
            {
                policy.RequireClaim(ClaimTypesConstants.Permission, permission);
            });
        }

        // Application Services
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddHttpClient<IBootstrapIconService, BootstrapIconService>();

        // Optional future services
        // builder.Services.AddScoped<IAuditLogService, AuditLogService>();
        // builder.Services.AddScoped<IDocumentStorageService, DocumentStorageService>();

        WebApplication app = builder.Build();

        // Middleware Pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }
        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();
        app.UseAntiforgery();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();
        app.Run();
    }
}
