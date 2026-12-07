namespace MovieBrowserApi.Models;

public class Movie
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string ImageUrl { get; set; }
    public required int TmdbId { get; set; }
}