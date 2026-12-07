using Microsoft.AspNetCore.Mvc;
using Moq;
using MovieBrowserApi.Controllers;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Dtos;
using MovieBrowserApi.Models.Pagination_Models;

namespace MovieBrowserApi.Tests.Controller_Tests;

public class MovieControllerTests
{
    private MovieController _controller;
    private Mock<IMovieService> _movieService;

    [SetUp]
    public void Setup()
    {
        _movieService = new Mock<IMovieService>();
        _controller = new MovieController(_movieService.Object);
    }

    [Test]
    public async Task GetMoviesAsync_WhenNoMovies_ShouldReturnNotFound()
    {
        var pagedResponse = new PagedResponse<MovieDto>
        {
            Data = [],
            PageNumber = 1,
            PageSize = 10,
            TotalPages = 0,
            TotalRecords = 0
        };
        var paginationParams = new PaginationParams
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = null
        };

        _movieService.Setup(x => x.GetMoviesAsync(It.IsAny<PaginationParams>())).ReturnsAsync(pagedResponse);

        var result = await _controller.GetMoviesAsync(paginationParams);

        Assert.That(result.Result, Is.Not.Null);
        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task GetMoviesAsync_ShouldReturnPagedResponse()
    {
        var pagedResponse = new PagedResponse<MovieDto>
        {
            Data = [new MovieDto { Title = "Test", ImageUrl = "Test.jpg", TmdbId = 1 }],
            PageNumber = 1,
            TotalPages = 1,
            TotalRecords = 1,
            PageSize = 10
        };
        var paginationParams = new PaginationParams
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = null
        };

        _movieService.Setup(x => x.GetMoviesAsync(It.IsAny<PaginationParams>())).ReturnsAsync(pagedResponse);

        var result = await _controller.GetMoviesAsync(paginationParams);

        Assert.That(result.Result, Is.Not.Null);
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(pagedResponse));
    }

    [Test]
    public async Task GetMovieByTitleAsync_WhenNoMovieFound_ShouldReturnNotFound()
    {
        _movieService.Setup(x => x.GetMovieByTitleAsync(It.IsAny<string>())).ReturnsAsync(default(MovieDto));

        var result = await _controller.GetMovieByTitleAsync("Test");

        Assert.That(result.Result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
            Assert.That(result.Value, Is.Null);
        });
    }

    [Test]
    public async Task GetMovieByTitleAsync_ShouldReturnCorrectMovieDto()
    {
        var dto = new MovieDto { Title = "Test", ImageUrl = "Test.jpg", TmdbId = 1 };
        _movieService.Setup(x => x.GetMovieByTitleAsync("Test")).ReturnsAsync(dto);

        var result = await _controller.GetMovieByTitleAsync("Test");

        Assert.That(result.Result, Is.Not.Null);
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(dto));
    }
}