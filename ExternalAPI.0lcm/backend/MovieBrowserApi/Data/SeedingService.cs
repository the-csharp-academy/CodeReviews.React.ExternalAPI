using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Seeding_Models;

namespace MovieBrowserApi.Data;

public class SeedingService
{
    public static async Task RunSeederAsync(ApiDbContext dbContext, IXlsxImportService importService, ILogger logger,
        SeedOptions seedingOptions)
    {
        try
        {
            await SeedDatabaseAsync(dbContext, importService, seedingOptions);
            logger.LogInformation("Finished seeding database");
        }
        catch (MissingSeedDataException ex)
        {
            logger.LogWarning(ex.Message);
            logger.LogWarning(
                "Please update your .xlsx seeding file with the proper information, or skip seeding using the program argument \"--skip-seeding\"");
        }
        catch (Exception ex)
        {
            logger.LogCritical(
                $"An unexpected error has occurred during seeding, and may have left the database in an unpredicted state: {ex.Message}");
            throw;
        }
    }

    private static async Task SeedDatabaseAsync(ApiDbContext dbContext, IXlsxImportService importService,
        SeedOptions options)
    {
        if (options.SkipSeeding)
            return;

        var seedData = importService.GetSeedData();

        if (!seedData.Movies.Any())
            throw new MissingSeedDataException("Movies");

        await dbContext.Movies.AddRangeAsync(seedData.Movies);
        await dbContext.SaveChangesAsync();
    }
}