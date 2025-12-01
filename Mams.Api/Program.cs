// Program.cs
using Mams.Data;
using Mams.Service.Interfaces;
using Mams.Service.Services;

using Microsoft.EntityFrameworkCore;

namespace Mams.Api;

public static class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();

        // Register application services
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddHttpClient<IBootstrapIconService, BootstrapIconService>();

        // Add DbContext using SQL Server.
        builder.Services.AddDbContext<MamsDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MamsDbConnection")));

        // Add OpenAPI
        builder.Services.AddOpenApi();

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
