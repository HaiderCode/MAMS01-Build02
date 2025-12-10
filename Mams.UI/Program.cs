// Program.cs (Mams.UI)
using Mams.Core.Constants;
using Mams.Data;
using Mams.Data.Repositories;
using Mams.Data.Services;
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

        // Controllers (API endpoints for Auth, etc.)
        builder.Services.AddControllers();

        // Register DbContext
        builder.Services.AddDbContext<MamsDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MamsDbConnection")));

        // Hosted services (startup tasks)
        builder.Services.AddHostedService<DatabaseInitializerService>();

        // Authentication & Authorization (cookie-based)
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "MAMS.Auth";
                options.LoginPath = "/login";
                options.LogoutPath = "/logout";
                options.AccessDeniedPath = "/";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                options.SlidingExpiration = true;
                options.Cookie.SameSite = SameSiteMode.Lax; // internal deployment safe
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

        // Authorization policies (permissions)
        AuthorizationBuilder authBuilder = builder.Services.AddAuthorizationBuilder();
        foreach (string permission in PermissionsConstants.GetAll())
        {
            authBuilder.AddPolicy(permission, policy =>
            {
                policy.RequireClaim(ClaimTypesConstants.Permission, permission);
            });
        }

        // Application Services
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddHttpClient<IBootstrapIconService, BootstrapIconService>();

        WebApplication app = builder.Build();

        // Middleware pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();
        app.UseAntiforgery();

        // Authentication + Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Static assets
        app.MapStaticAssets();

        // Map controllers (Auth endpoints)
        app.MapControllers();

        // Map Blazor components
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}
