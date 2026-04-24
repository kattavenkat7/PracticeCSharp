using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Practice.Service;

/// <summary>
/// IDesignTimeDbContextFactory is used by EF Core CLI tools (dotnet ef migrations add, dotnet ef database update)
/// at design time to create an instance of AppDbContext without needing a running application.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var currentDirectory = Directory.GetCurrentDirectory();
        var startupProjectDirectory = Path.GetFullPath(Path.Combine(currentDirectory, "..", "Practice.WebApi"));

        var configuration = new ConfigurationBuilder()
            .SetBasePath(currentDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddJsonFile(Path.Combine(startupProjectDirectory, "appsettings.json"), optional: true)
            .AddJsonFile(Path.Combine(startupProjectDirectory, $"appsettings.{environment}.json"), optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found. Add it to appsettings.json or environment variables."
            );
        }

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
