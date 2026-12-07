using Microsoft.EntityFrameworkCore;
using MovieBrowserApi.Data;
using MovieBrowserApi.Interfaces.Repository_Interfaces;
using MovieBrowserApi.Models;

namespace MovieBrowserApi.Repositories;

public class MovieRepo(ApiDbContext dbContext) : IMovieRepo
{
    public IQueryable<Movie> GetAllMovies()
    {
        return dbContext.Movies
            .OrderBy(movie => movie.Title);
    }

    public async Task<Movie?> GetMovieByTitleAsync(string title)
    {
        return await dbContext.Movies.FirstOrDefaultAsync(m => m.Title == title);
    }
}