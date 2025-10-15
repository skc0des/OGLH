using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OGLH.Application.Interfaces;
using OGLH.Infrastructure.Data;
using OGLH.Infrastructure.Repositories;
using OGLH.Infrastructure.Services;

namespace OGLH.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            var dbProvider = config.GetValue<string>("DatabaseProvider");

            if (dbProvider == "SqlServer")
            {
                services.AddDbContext<ApplicationDbContext>(opts =>
                    opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));
                    // "DatabaseProvider": "SqlServer",
  // "ConnectionStrings": {
  //   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MyAppDb;Trusted_Connection=True;"
  // },
            }
            else if (dbProvider == "Postgres")
            {
                services.AddDbContext<ApplicationDbContext>(opts =>
                    opts.UseNpgsql(config.GetConnectionString("DefaultConnection")));
            }
            else
            {
                throw new Exception("Unsupported database provider. Please check configuration.");
            }
            // //  Use SQL Server in production
            // services.AddDbContext<ApplicationDbContext>(opts =>
            //     opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();

            // JWT service implementation
            services.AddSingleton<IJwtService, JwtService>();

            return services;
        }
    }
}
