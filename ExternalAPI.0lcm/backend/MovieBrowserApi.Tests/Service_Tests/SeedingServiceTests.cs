using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Moq;
using MovieBrowserApi.Data;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models;
using MovieBrowserApi.Models.Seeding_Models;

namespace MovieBrowserApi.Tests.Service_Tests;

public class SeedingServiceTests
{
    private SqliteConnection _connection;
    private ApiDbContext _dbContext;
    private FakeLogger _logger;
    private Mock<IXlsxImportService> _xlsxImportService;

    [SetUp]
    public void Setup()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApiDbContext>().UseSqlite(_connection).Options;
        _dbContext = new ApiDbContext(options);
        _dbContext.Database.EnsureCreated();

        _xlsxImportService = new Mock<IXlsxImportService>();
        _logger = new FakeLogger();
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    [Test]
    public async Task RunSeederAsync_WhenSkipSeeding_DoesNotImportOrSeed()
    {
        await SeedingService.RunSeederAsync(_dbContext, _xlsxImportService.Object, _logger,
            new SeedOptions { SkipSeeding = true });

        _xlsxImportService.Verify(x => x.GetSeedData(), Times.Never);
        Assert.That(await _dbContext.Movies.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task RunSeederAsync_SeedsImportedData()
    {
        _xlsxImportService.Setup(x => x.GetSeedData()).Returns(new SeedData
        {
            Movies =
            [
                new Movie { Title = "MovieA", ImageUrl = "MovieA.jpg", TmdbId = 1 },
                new Movie { Title = "MovieB", ImageUrl = "MovieB.jpg", TmdbId = 2 }
            ]
        });

        await SeedingService.RunSeederAsync(_dbContext, _xlsxImportService.Object, _logger, new SeedOptions());

        _dbContext.ChangeTracker.Clear();
        var titles = await _dbContext.Movies.Select(m => m.Title).ToListAsync();
        Assert.That(titles, Is.EquivalentTo(["MovieA", "MovieB"]));
    }

    [Test]
    public async Task RunSeederAsync_WhenNoMoviesToSeed_ShouldLogWarningAndNotSeed()
    {
        _xlsxImportService.Setup(x => x.GetSeedData()).Returns(new SeedData { Movies = [] });

        await SeedingService.RunSeederAsync(_dbContext, _xlsxImportService.Object, _logger, new SeedOptions());
        Assert.That(await _dbContext.Movies.CountAsync(), Is.Zero);
        Assert.That(_logger.Collector.GetSnapshot().Any(r => r.Level == LogLevel.Warning), Is.True);
    }

    [Test]
    public void RunSeederAsync_WhenUnexpectedErrorOccurs_ShouldLogCriticalAndThrows()
    {
        _xlsxImportService.Setup(x => x.GetSeedData()).Throws(new InvalidOperationException("Test"));

        Assert.ThrowsAsync<InvalidOperationException>(() =>
            SeedingService.RunSeederAsync(_dbContext, _xlsxImportService.Object, _logger, new SeedOptions()));
        Assert.That(_logger.LatestRecord.Level, Is.EqualTo(LogLevel.Critical));
    }
}