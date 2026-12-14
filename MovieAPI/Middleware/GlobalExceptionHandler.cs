using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Exceptions;
using Movie.Service.Contracts;

namespace MovieAPI.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, 
        IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException =>
                (404, "Not Found", exception.Message),
            BadRequestException =>
                (400, "Bad Request", exception.Message),
            ConflictException =>
                (409, "Conflict", exception.Message),
            _ => 
                (500, "Internal Server Error", "An unexpected error occurred.")
        };

        if (statusCode > 500)
        {
            _logger.LogError(exception, "An unexpected error occurred.");
        }
        else { 
            _logger.LogWarning(
                "Request failed with status code: {StatusCode} : {Message}", 
                statusCode, detail);
        }

        var problemDetails = new ProblemDetails
        {
            Type = "about:blank",
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;

        httpContext.Response.StatusCode = statusCode;

        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

    }
}
