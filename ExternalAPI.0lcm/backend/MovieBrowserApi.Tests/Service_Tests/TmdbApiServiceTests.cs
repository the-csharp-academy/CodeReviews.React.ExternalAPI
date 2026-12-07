using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using MovieBrowserApi.Services;
using MovieBrowserApi.Tests.Classes;

namespace MovieBrowserApi.Tests.Service_Tests;

public class TmdbApiServiceTests
{
    private FakeLogger<TmdbApiService> _logger;

    [SetUp]
    public void Setup()
    {
        _logger = new FakeLogger<TmdbApiService>();
    }

    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.Unauthorized)]
    [TestCase(HttpStatusCode.TooManyRequests)]
    public void GetTmdbInfoForMovieAsync_WhenHttpRequestExceptionIsCaught_ShouldLogWarningAndRethrow(
        HttpStatusCode status)
    {
        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(status));
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://testApi.example.com") };
        var service = new TmdbApiService(client, _logger);

        Assert.ThrowsAsync<HttpRequestException>(() => service.GetTmdbInfoForMovieAsync(1234));

        Assert.That(handler.Requests, Has.Count.EqualTo(1));
        Assert.That(handler.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/3/movie/1234"));
        Assert.Multiple(() =>
        {
            Assert.That(_logger.Collector.Count, Is.GreaterThan(0));
            Assert.That(_logger.LatestRecord.Level, Is.EqualTo(LogLevel.Warning));
        });
    }

    [Test]
    public async Task GetTmdbInfoForMovieAsync_When404ExceptionIsCaught_ShouldReturnNullAndNotThrowOrLog()
    {
        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://testApi.example.com") };
        var service = new TmdbApiService(client, _logger);

        var movie = await service.GetTmdbInfoForMovieAsync(1234);

        Assert.That(handler.Requests, Has.Count.EqualTo(1));
        Assert.That(handler.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/3/movie/1234"));
        Assert.That(movie, Is.Null);
        Assert.That(_logger.Collector.Count, Is.Zero);
    }

    [Test]
    public async Task GetTmdbInfoForMovieAsync_WhenResponseIsReturned_ShouldParseResponseToDtoAndReturn()
    {
        const string json = """{"overview":"This is a test overview","vote_average":7.89}""";
        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://testApi.example.com") };
        var service = new TmdbApiService(client, _logger);

        var movie = await service.GetTmdbInfoForMovieAsync(1234);

        Assert.That(movie, Is.Not.Null);
        Assert.That(handler.Requests, Has.Count.EqualTo(1));
        Assert.That(handler.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/3/movie/1234"));
        Assert.Multiple(() =>
        {
            Assert.That(movie.Description, Is.EqualTo("This is a test overview"));
            Assert.That(movie.Rating, Is.EqualTo(7.89));
        });
    }
}