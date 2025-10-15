// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Design;
// using Microsoft.Extensions.Configuration;
// using System.IO;

// namespace OGLH.Infrastructure.Data
// {
//     public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
//     {
//         public ApplicationDbContext CreateDbContext(string[] args)
//         {
//             IConfigurationRoot configuration = new ConfigurationBuilder()
//                 .SetBasePath(Directory.GetCurrentDirectory())
//                 .AddJsonFile("../OGLH.Api/appsettings.json")
//                 .Build();

//             var connectionString = configuration.GetConnectionString("DefaultConnection");
//             var dbProvider = configuration.GetValue<string>("DatabaseProvider");

//             var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

//             if (dbProvider == "SqlServer")
//                 optionsBuilder.UseSqlServer(connectionString);
//             else if (dbProvider == "Postgres")
//                 optionsBuilder.UseNpgsql(connectionString);
//             else
//                 throw new Exception("Unsupported database provider for migrations.");

//             return new ApplicationDbContext(optionsBuilder.Options);
//         }
//     }
// }
