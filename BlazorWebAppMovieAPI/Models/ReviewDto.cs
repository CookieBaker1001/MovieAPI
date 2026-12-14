namespace BlazorWebAppMovieAPI.Models;

public record ReviewDto(
    string ReviewerName, 
    string Comment, 
    int Rating);
