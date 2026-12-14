using BlazorWebAppMovieAPI.Models;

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
        return await client.GetFromJsonAsync<List<MovieDto>>("api/movies");
    }

    public async Task<MovieDto?> GetMovieByIdAsync(int id)
    {
        using var client = CreateClient();
        return await client.GetFromJsonAsync<MovieDto?>($"api/movies/{id}");
    }

    public async Task<MovieDto?> CreateMovieAsync(CreateMovieDto createMovieDto) { 
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("api/movies", createMovieDto);

        if (response.IsSuccessStatusCode) { 
            return await response.Content.ReadFromJsonAsync<MovieDto>();
        }

        return null;
    }
}
