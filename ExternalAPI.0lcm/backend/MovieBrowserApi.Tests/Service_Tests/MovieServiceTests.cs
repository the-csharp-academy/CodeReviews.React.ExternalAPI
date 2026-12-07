using MockQueryable;
using Moq;
using MovieBrowserApi.Interfaces.Repository_Interfaces;
using MovieBrowserApi.Models;
using MovieBrowserApi.Models.Pagination_Models;
using MovieBrowserApi.Services;

namespace MovieBrowserApi.Tests.Service_Tests;

public class MovieServiceTests
{
    private Mock<IMovieRepo> _movieRepo;

    [SetUp]
    public void Setup()
    {
        _movieRepo = new Mock<IMovieRepo>();
    }

    private MovieService CreateService()
    {
        return new MovieService(_movieRepo.Object);
    }

    [Test]
    public async Task GetMoviesAsync_WhenDatabaseIsEmpty_ShouldReturnPagedResponseWithEmptyData()
    {
        var databaseQueryable = new List<Movie>().BuildMock();
        _movieRepo.Setup(r => r.GetAllMovies()).Returns(databaseQueryable);

        var paginationParams = new PaginationParams
        {
            PageSize = 1,
            PageNumber = 1,
            SearchTerm = null
        };

        var result = await CreateService().GetMoviesAsync(paginationParams);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data, Is.Empty);
    }

    [Test]
    public async Task GetMoviesAsync_WhenSearchTermIsPresent_ShouldFilterResults()
    {
        var movies = new List<Movie>
        {
            new() { Title = "firstTestMovie", ImageUrl = "firstTestMovie.jpg", TmdbId = 1 },
            new() { Title = "secondTestMovie", ImageUrl = "secondTestMovie.jpg", TmdbId = 2 }
        };
        _movieRepo.Setup(r => r.GetAllMovies()).Returns(movies.BuildMock());

        var paginatonParams = new PaginationParams
        {
            PageSize = 2,
            PageNumber = 1,
            SearchTerm = "second"
        };

        var result = await CreateService().GetMoviesAsync(paginatonParams);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data, Has.Count.EqualTo(1));
        Assert.That(result.Data.First().Title, Is.EqualTo("secondTestMovie"));
    }

    [Test]
    public async Task GetMoviesAsync_ShouldReturnCorrectPage()
    {
        var movies = new List<Movie>
        {
            new() { Title = "firstTestMovie", ImageUrl = "firstTestMovie.jpg", TmdbId = 1 },
            new() { Title = "secondTestMovie", ImageUrl = "secondTestMovie.jpg", TmdbId = 2 }
        };
        _movieRepo.Setup(r => r.GetAllMovies()).Returns(movies.BuildMock());

        var paginationParams = new PaginationParams
        {
            PageSize = 1,
            PageNumber = 2,
            SearchTerm = null
        };

        var result = await CreateService().GetMoviesAsync(paginationParams);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data.First().Title, Is.EqualTo("secondTestMovie"));
        });
    }

    [Test]
    public async Task GetMovieByTitleAsync_ShouldReturnCorrectMovie()
    {
        var movies = new List<Movie>
        {
            new() { Id = 1, Title = "firstTestMovie", ImageUrl = "firstTestMovie.jpg", TmdbId = 1 },
            new() { Id = 2, Title = "secondTestMovie", ImageUrl = "secondTestMovie.jpg", TmdbId = 2 }
        };

        _movieRepo.Setup(r => r.GetMovieByTitleAsync("firstTestMovie")).ReturnsAsync(movies.First());
        _movieRepo.Setup(r => r.GetMovieByTitleAsync("secondTestMovie")).ReturnsAsync(movies.Last());

        var result = await CreateService().GetMovieByTitleAsync("secondTestMovie");

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Title, Is.EqualTo("secondTestMovie"));
    }

    [Test]
    public async Task GetMovieByTitleAsync_WhenNoMovieIsFound_ShouldReturnNull()
    {
        _movieRepo.Setup(r => r.GetMovieByTitleAsync(It.IsAny<string>())).ReturnsAsync(default(Movie));
        var result = await CreateService().GetMovieByTitleAsync("testMovie");
        Assert.That(result, Is.Null);
    }
}