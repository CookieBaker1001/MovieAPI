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

    #region Movies
    private HttpClient CreateClient() => 
        _httpClientFactory.CreateClient("MovieAPI");

    public async Task<List<MovieDto>> GetMoviesAsync()
    {
        using var client = _httpClientFactory.CreateClient("MovieAPI");
        var result = await client.GetFromJsonAsync<PagedResult<MovieDto>>("api/v1/movies");
        return result?.Data.ToList() ?? new List<MovieDto>();
    }

    public async Task<MovieDto?> GetMovieByIdAsync(int id)
    {
        using var client = CreateClient();
        return await client.GetFromJsonAsync<MovieDto?>($"api/v1/movies/{id}");
    }

    public async Task<MovieSummaryDto?> GetMovieSummaryByIdAsync(int id)
    {
        using var client = CreateClient();
        return await client.GetFromJsonAsync<MovieSummaryDto?>($"api/v1/movies/{id}/details");
    }

    public async Task<MovieDto?> CreateMovieAsync(CreateMovieDto createMovieDto) 
    {

        Console.WriteLine($"Creating movie: {createMovieDto.Title}");

        var client = CreateClient();

        var response = await client.PostAsJsonAsync("api/v1/movies", createMovieDto);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode) {
            Console.WriteLine($"Status code: {response.StatusCode}");
            Console.WriteLine($"Response: {responseContent}");

            return null;
        }

        return await response.Content.ReadFromJsonAsync<MovieDto>();
    }

    public async Task UpdateMovieAsync(int id, UpdateMovieDto updateMovieDto) 
    { 
        using var client = CreateClient();
        await client.PutAsJsonAsync($"api/v1/movies/{id}", updateMovieDto);
    }

    public async Task<bool> DeleteMovieAsync(int id)
    {
        using var client = CreateClient();
        var response = await client.DeleteAsync($"api/v1/movies/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }
        return true;
    }
    #endregion Movies

    #region Genres
    public async Task<List<GenreDto>> GetGenresAsync()
    {
        using var client = CreateClient();
        var result = await client.GetFromJsonAsync<List<GenreDto>>("api/v1/movies/genres");
        return result ?? new List<GenreDto>();
    }
    #endregion Genres

    #region Actors
    public async Task<List<ActorDto>> GetActorsAsync()
    {
        using var client = CreateClient();
        var result = await client.GetFromJsonAsync<PagedResult<ActorDto>>("api/v1/actors");
        return result?.Data.ToList() ?? new List<ActorDto>();
    }
    #endregion Actors
}
