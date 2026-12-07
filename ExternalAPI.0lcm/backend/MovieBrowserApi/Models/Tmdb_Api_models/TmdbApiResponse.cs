using System.Text.Json.Serialization;

namespace MovieBrowserApi.Models.Tmdb_Api_models;

public class TmdbApiResponse
{
    [JsonPropertyName("overview")] public string Description { get; set; } = "No description found";
    [JsonPropertyName("vote_average")] public double Rating { get; set; }
}