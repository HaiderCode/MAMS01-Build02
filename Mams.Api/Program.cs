// Program.cs (Mams.Api)
using Mams.Data;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;
using Mams.Service.Services;

using Microsoft.EntityFrameworkCore;

namespace Mams.Api;

public static class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Add controllers (API endpoints)
        builder.Services.AddControllers();

        // Register application services and repositories
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();

        // Register DbContext for migrations and runtime processes
        builder.Services.AddDbContext<MamsDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MamsDbConnection")));

        // Add OpenAPI (Swagger)
        builder.Services.AddOpenApi();

        WebApplication app = builder.Build();

        // Configure middleware pipeline
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        else
        {
            app.UseExceptionHandler("/error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        // Authentication + Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Map controllers
        app.MapControllers();

        app.Run();
    }
}
