using Microsoft.EntityFrameworkCore;
using MovieBrowserApi.Interfaces.Repository_Interfaces;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Dtos;
using MovieBrowserApi.Models.Pagination_Models;

namespace MovieBrowserApi.Services;

public class MovieService(IMovieRepo repo) : IMovieService
{
    public async Task<PagedResponse<MovieDto>> GetMoviesAsync(PaginationParams paginationParams)
    {
        var queryable = repo.GetAllMovies();

        if (!string.IsNullOrEmpty(paginationParams.SearchTerm))
            queryable = queryable.Where(m =>
                m.Title.ToLower().Contains(paginationParams.SearchTerm.ToLower()));

        var totalRecords = await queryable.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalRecords / paginationParams.PageSize);
        var data = await queryable
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .Select(movie => new MovieDto
            {
                Title = movie.Title,
                ImageUrl = movie.ImageUrl,
                TmdbId = movie.TmdbId
            }).ToListAsync();

        return new PagedResponse<MovieDto>
        {
            Data = data, TotalPages = totalPages, TotalRecords = totalRecords, PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<MovieDto?> GetMovieByTitleAsync(string movieTitle)
    {
        var movie = await repo.GetMovieByTitleAsync(movieTitle);
        return movie is null
            ? null
            : new MovieDto
            {
                Title = movie.Title,
                ImageUrl = movie.ImageUrl,
                TmdbId = movie.TmdbId
            };
    }
}