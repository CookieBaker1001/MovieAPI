namespace BlazorWebAppMovieAPI.Models
{
    public record CreateMovieDto(
        string Title, 
        int Year, 
        string Genre, 
        int Duration,
        string Synopsis,
        string Language,
        int Budget);
}
