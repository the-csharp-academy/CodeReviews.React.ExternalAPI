using MovieBrowserApi.Models;

namespace MovieBrowserApi.Interfaces.Repository_Interfaces;

public interface IMovieRepo
{
    public IQueryable<Movie> GetAllMovies();
    public Task<Movie?> GetMovieByTitleAsync(string title);
}