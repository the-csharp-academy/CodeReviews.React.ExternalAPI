using MovieBrowserApi.Models.Dtos;
using MovieBrowserApi.Models.Pagination_Models;

namespace MovieBrowserApi.Interfaces.Service_Interfaces;

public interface IMovieService
{
    public Task<PagedResponse<MovieDto>> GetMoviesAsync(PaginationParams paginationParams);
    public Task<MovieDto?> GetMovieByTitleAsync(string movieTitle);
}