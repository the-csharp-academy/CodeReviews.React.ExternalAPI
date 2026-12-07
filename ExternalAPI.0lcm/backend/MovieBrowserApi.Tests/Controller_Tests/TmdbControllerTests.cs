using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Moq;
using MovieBrowserApi.Controllers;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Dtos;
using JsonException = System.Text.Json.JsonException;

namespace MovieBrowserApi.Tests.Controller_Tests;

public class TmdbControllerTests
{
    private TmdbController _controller;
    private Mock<ITmdbApiService> _service;

    [SetUp]
    public void SetUp()
    {
        _service = new Mock<ITmdbApiService>();
        _controller = new TmdbController(_service.Object);
    }

    [Test]
    public async Task GetTmdbInfoAsync_ShouldReturnOkObjectResultWithDto()
    {
        var dto = new TmdbDto { Description = "Test description", Rating = 7.86 };
        _service.Setup(x => x.GetTmdbInfoForMovieAsync(It.IsAny<int>())).ReturnsAsync(dto);

        var response = await _controller.GetTmdbInfoAsync(It.IsAny<int>());

        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
        var result = response.Result as OkObjectResult;
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Value, Is.Not.Null);
        Assert.That(result.Value, Is.EqualTo(dto));
    }

    [Test]
    public async Task GetTmdbInfoAsync_WhenServiceReturnsNull_ShouldReturnEmptyNotFoundResult()
    {
        _service.Setup(x => x.GetTmdbInfoForMovieAsync(It.IsAny<int>())).ReturnsAsync(default(TmdbDto));

        var response = await _controller.GetTmdbInfoAsync(It.IsAny<int>());

        Assert.Multiple(() =>
        {
            Assert.That(response.Value, Is.Null);
            Assert.That(response.Result, Is.InstanceOf<NotFoundResult>());
        });
    }

    [TestCase(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest)]
    [TestCase(HttpStatusCode.TooManyRequests, HttpStatusCode.TooManyRequests)]
    [TestCase(HttpStatusCode.InternalServerError, HttpStatusCode.BadGateway)]
    public async Task GetTmdbInfoAsync_WhenHttpRequestExceptionIsCaught_ShouldReturnCorrectResponse(
        HttpStatusCode exceptionStatusCode, HttpStatusCode expectedResponseStatusCode)
    {
        _service.Setup(x => x.GetTmdbInfoForMovieAsync(It.IsAny<int>()))
            .ThrowsAsync(new HttpRequestException("Bad Request", null, exceptionStatusCode));

        var response = await _controller.GetTmdbInfoAsync(It.IsAny<int>());

        Assert.Multiple(() =>
        {
            Assert.That(response.Value, Is.Null);
            Assert.That(response.Result, Is.Not.Null);
        });
        var result = response.Result as IStatusCodeActionResult;
        Assert.That(result!.StatusCode, Is.EqualTo((int)expectedResponseStatusCode));
    }

    [Test]
    public async Task GetTmdbInfoAsync_WhenJsonExceptionIsCaught_ShouldReturnBadGatewayResponse()
    {
        _service.Setup(x => x.GetTmdbInfoForMovieAsync(It.IsAny<int>())).ThrowsAsync(new JsonException());

        var response = await _controller.GetTmdbInfoAsync(It.IsAny<int>());

        Assert.Multiple(() =>
        {
            Assert.That(response.Value, Is.Null);
            Assert.That(response.Result, Is.Not.Null);
        });
        var result = response.Result as IStatusCodeActionResult;
        Assert.That(result!.StatusCode, Is.EqualTo((int)HttpStatusCode.BadGateway));
    }
}