using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieBrowserApi.Data;
using MovieBrowserApi.Models;
using MovieBrowserApi.Repositories;

namespace MovieBrowserApi.Tests.Repository_Tests;

public class MovieRepoIntegrationTests
{
    private SqliteConnection _connection;
    private ApiDbContext _dbContext;
    private MovieRepo _repo;

    [SetUp]
    public void Setup()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApiDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new ApiDbContext(options);
        _dbContext.Database.EnsureCreated();
        _repo = new MovieRepo(_dbContext);
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    private static Movie CreateMovie(int id = 1, string title = "Test", int tmdbId = 1)
    {
        return new Movie { Id = id, Title = title, ImageUrl = $"{title}.jpg", TmdbId = tmdbId };
    }

    private async Task SeedAsync(params Movie[] movies)
    {
        _dbContext.Movies.AddRange(movies);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
    }

    [Test]
    public void GetAllMovies_WhenEmpty_ShouldReturnEmptyQueryable()
    {
        Assert.That(_repo.GetAllMovies().ToList(), Is.Empty);
    }

    [Test]
    public async Task GetAllMovies_ReturnsAllMoviesOrderedByTitle()
    {
        await SeedAsync(
            CreateMovie(1, "Carrot"),
            CreateMovie(2, "apple", 2),
            CreateMovie(3, "BANANA", 3));

        var titles = _repo.GetAllMovies().Select(m => m.Title).ToList();

        Assert.That(titles, Is.EqualTo(new[] { "apple", "BANANA", "Carrot" }));
    }

    [Test]
    public async Task GetMovieByTitleAsync_ReturnsCorrectMovie()
    {
        await SeedAsync(
            CreateMovie(1, "TestA"),
            CreateMovie(2, "TestB", 2));

        var result = await _repo.GetMovieByTitleAsync("TestB");

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(2));
            Assert.That(result.Title, Is.EqualTo("TestB"));
            Assert.That(result.TmdbId, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task GetMovieByTitleAsync_WhenNoMovieFound_ReturnsNull()
    {
        await SeedAsync(
            CreateMovie(1, "TestA"),
            CreateMovie(2, "TestB", 2));

        var result = await _repo.GetMovieByTitleAsync("TestC");

        Assert.That(result, Is.Null);
    }
}