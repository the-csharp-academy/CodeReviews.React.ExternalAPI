namespace MovieBrowserApi.Models.Dtos;

public class MovieDto
{
    public required string Title { get; set; }
    public required string ImageUrl { get; set; }
    public required int TmdbId { get; set; }
}