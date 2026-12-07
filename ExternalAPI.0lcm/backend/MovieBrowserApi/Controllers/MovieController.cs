using Microsoft.AspNetCore.Mvc;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Dtos;
using MovieBrowserApi.Models.Pagination_Models;

namespace MovieBrowserApi.Controllers;

[ApiController]
[Route("api/movies")]
public class MovieController(IMovieService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<MovieDto>>> GetMoviesAsync(
        [FromQuery] PaginationParams paginationParams)
    {
        var response = await service.GetMoviesAsync(paginationParams);
        return response.Data.Count == 0 ? NotFound() : Ok(response);
    }

    [HttpGet("{title}")]
    public async Task<ActionResult<MovieDto>> GetMovieByTitleAsync(string title)
    {
        var response = await service.GetMovieByTitleAsync(title);
        return response is null ? NotFound() : Ok(response);
    }
}