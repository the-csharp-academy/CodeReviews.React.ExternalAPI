using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MovieBrowserApi.Data;

public class ApiDbContextFactory : IDesignTimeDbContextFactory<ApiDbContext>
{
    public ApiDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        var connectionString = Environment.ExpandEnvironmentVariables(
            configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Could not find any value for Database:ConnectionString in the provided json file"));

        var optionsBuilder = new DbContextOptionsBuilder<ApiDbContext>();
        optionsBuilder.UseSqlite(connectionString);
        return new ApiDbContext(optionsBuilder.Options);
    }
}