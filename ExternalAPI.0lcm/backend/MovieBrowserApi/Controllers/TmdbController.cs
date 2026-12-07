using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Dtos;

namespace MovieBrowserApi.Controllers;

[ApiController]
[Route("api/tmdb")]
public class TmdbController(ITmdbApiService service) : ControllerBase
{
    [HttpGet("{tmdbId:int}")]
    public async Task<ActionResult<TmdbDto>> GetTmdbInfoAsync(int tmdbId)
    {
        try
        {
            var info = await service.GetTmdbInfoForMovieAsync(tmdbId);
            return info is null ? NotFound() : Ok(info);
        }
        catch (HttpRequestException ex)
        {
            return ex.StatusCode switch
            {
                HttpStatusCode.BadRequest => BadRequest(),
                HttpStatusCode.TooManyRequests => Problem("Too many requests to external API. Please slow down",
                    statusCode: StatusCodes.Status429TooManyRequests, title: "Too many requests"),
                _ => Problem("An external API has returned an invalid response",
                    statusCode: StatusCodes.Status502BadGateway, title: "Bad Gateway")
            };
        }
        catch (JsonException)
        {
            return Problem(
                "An external API has returned an invalid response or otherwise something went wrong while attempting to deserialize response",
                statusCode: StatusCodes.Status502BadGateway, title: "Bad Gateway");
        }
    }
}