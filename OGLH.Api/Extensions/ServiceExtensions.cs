using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OGLH.Application.Interfaces;
using OGLH.Application.Services;
using OGLH.Infrastructure.Data;
using OGLH.Infrastructure.Repositories;
using OGLH.Infrastructure.Services;
using System.Text;
using Microsoft.Extensions.Configuration;
using FluentValidation.AspNetCore;
using System;
using FluentValidation;

namespace OGLH.Api.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            return services;
        }

    //     public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    //     {
    //         // DB - InMemory for demo; swap UseSqlServer for production
    //         services.AddDbContext<ApplicationDbContext>(opts =>
    //             opts.UseInMemoryDatabase("OGLH_Db"));

    // //         services.AddDbContext<ApplicationDbContext>(opts =>
    // // opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));
    

    //         // Repositories
    //         services.AddScoped<IUserRepository, UserRepository>();

    //         // JWT implementation
    //         services.AddSingleton<IJwtService, JwtService>();

    //         return services;
    //     }

        public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration config)
        {
            var key = config["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("Jwt:Key not configured");

            var keyBytes = Encoding.UTF8.GetBytes(key);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false, // enable and configure in production
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ClockSkew = TimeSpan.Zero
                };
            });

            return services;
        }

         public static IServiceCollection AddFluentValidationServices(this IServiceCollection services)
        {
            // Register validators from the assembly containing Program
            services.AddValidatorsFromAssemblyContaining<Program>();

            // Enable automatic validation and client-side adapters
            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();

            return services;
        }
    }
}
