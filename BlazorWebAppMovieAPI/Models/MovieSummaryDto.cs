namespace BlazorWebAppMovieAPI.Models;

public record MovieSummaryDto(
    string Title,
    int Year,
    int Duration,
    string Genre,
    string? Synopsis,
    string? Language,
    int? Budget,
    List<ReviewDto> Reviews,
    List<ActorDto> Actors
    );
