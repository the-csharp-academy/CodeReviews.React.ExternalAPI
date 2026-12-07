using MovieBrowserApi.Models.Dtos;

namespace MovieBrowserApi.Interfaces.Service_Interfaces;

public interface ITmdbApiService
{
    public Task<TmdbDto?> GetTmdbInfoForMovieAsync(int tmdbId);
}