using System.Net;
using System.Text.Json;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Dtos;
using MovieBrowserApi.Models.Tmdb_Api_models;

namespace MovieBrowserApi.Services;

public class TmdbApiService(HttpClient client, ILogger<TmdbApiService> logger) : ITmdbApiService
{
    public async Task<TmdbDto?> GetTmdbInfoForMovieAsync(int tmdbId)
    {
        try
        {
            var response = await client.GetFromJsonAsync<TmdbApiResponse>($"/3/movie/{tmdbId}");
            return response is null
                ? null
                : new TmdbDto
                {
                    Description = response.Description,
                    Rating = response.Rating
                };
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(
                "An unexpected Http request exception was caught when contacting external API. {ExMessage}",
                ex.Message);
            throw;
        }
        catch (JsonException ex)
        {
            logger.LogWarning(
                "A JsonException has occurred while attempting to act as a gateway to an external API. {ExMessage}",
                ex.Message);
            throw;
        }
    }
}