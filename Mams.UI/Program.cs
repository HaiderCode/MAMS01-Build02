// Program.cs (Mams.UI)

using Mams.Core.Constants;
using Mams.Data;
using Mams.Data.IRepositories;
using Mams.Data.Repositories;
using Mams.Data.Services;
using Mams.Service.Interfaces;
using Mams.Service.Services;
using Mams.UI.Components;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace Mams.UI;

/// <summary>
/// Application entry point and host configuration.
/// </summary>
public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Blazor + Razor Components
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        // Controllers (API endpoints for Auth, etc.)
        builder.Services.AddControllers();

        builder.Services.AddDbContextFactory<MamsDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MamsDbConnection")));

        // Hosted services (startup tasks)
        builder.Services.AddHostedService<DatabaseInitializerService>();

        // Antiforgery: register service so server can validate tokens in controllers/actions.
        builder.Services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";
            options.Cookie.SameSite = SameSiteMode.Lax;
        });

        // Authentication & Authorization (cookie-based)
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "MAMS.Auth";
                options.LoginPath = "/login";
                options.LogoutPath = "/logout";
                options.AccessDeniedPath = "/accessdenied";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                options.SlidingExpiration = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                // For local development you may set SecurePolicy based on environment.
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

        // Authorization policies (permissions)
        var authBuilder = builder.Services.AddAuthorizationBuilder();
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
        builder.Services.AddHttpClient<IBootstrapIconService, BootstrapIconService>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddScoped<IDepartmentRepresentativeService, DepartmentRepresentativeService>();
        builder.Services.AddScoped<IDepartmentService, DepartmentService>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<ILocationService, LocationService>();
        builder.Services.AddScoped<IMedicalAssetService, MedicalAssetService>();
        builder.Services.AddScoped<IServiceTicketService, ServiceTicketService>();
        builder.Services.AddScoped<IUserService, UserService>();

        // Repositories
        builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
        builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        builder.Services.AddScoped<IDepartmentRepresentativeRepository, DepartmentRepresentativeRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<ILocationRepository, LocationRepository>();
        builder.Services.AddScoped<IMedicalAssetRepository, MedicalAssetRepository>();
        builder.Services.AddScoped<IServiceTicketRepository, ServiceTicketRepository>();


        var app = builder.Build();

        // Middleware pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        // Authentication + Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Antiforgery middleware is required when endpoints/components carry antiforgery metadata.
        app.UseAntiforgery();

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
