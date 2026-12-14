using BlazorWebAppMovieAPI.Models;
using Movie.Core.Pagination;

namespace BlazorWebAppMovieAPI.Services;

public class MovieAPIService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MovieAPIService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateClient() => 
        _httpClientFactory.CreateClient("MovieAPI");

    public async Task<List<MovieDto>> GetMoviesAsync()
    {
        using var client = _httpClientFactory.CreateClient("MovieAPI");
        var result = await client.GetFromJsonAsync<PagedResult<MovieDto>>("api/movies");
        return result?.Data.ToList() ?? new List<MovieDto>();
    }

    public async Task<MovieDto?> GetMovieByIdAsync(int id)
    {
        using var client = CreateClient();
        return await client.GetFromJsonAsync<MovieDto?>($"api/movies/{id}");
    }

    public async Task<MovieSummaryDto?> GetMovieSummaryByIdAsync(int id)
    {
        using var client = CreateClient();
        return await client.GetFromJsonAsync<MovieSummaryDto?>($"api/movies/{id}/details");
    }

    public async Task<MovieDto?> CreateMovieAsync(CreateMovieDto createMovieDto) { 
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("api/movies", createMovieDto);

        if (response.IsSuccessStatusCode) { 
            return await response.Content.ReadFromJsonAsync<MovieDto>();
        }

        return null;
    }

    public async Task<List<ActorDto>> GetActorsAsync()
    {
        using var client = CreateClient();
        var result = await client.GetFromJsonAsync<PagedResult<ActorDto>>("api/actors");
        return result?.Data.ToList() ?? new List<ActorDto>();
    }
}
