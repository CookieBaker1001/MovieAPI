using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Movie.Core.DomainContracts;
using Movie.Data.Context;
using Movie.Data.Repositories;
using Movie.Data.Seeder;
using Movie.Service.Contracts;
using Movie.Services;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.JsonPatch;
using MovieAPI.Middleware;
using Asp.Versioning;

namespace MovieAPI;

/// <summary>
/// Entry point for the MovieAPI application. Configures services, middleware, and the HTTP request pipeline.
/// </summary>
public class Program
{
    /// <summary>
    /// Main method that configures and runs the MovieAPI application. Sets up services, middleware, and the HTTP request pipeline, including database context, repositories, service manager, controllers, and Swagger for API documentation.
    /// </summary>
    /// <param name="args">Arguments passed to the application.</param>
    /// <exception cref="InvalidOperationException">Thrown if/when the connection string is not found.</exception>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("MovieAPIContext") ?? throw new InvalidOperationException("Connection string 'MovieAPIContext' not found.");
        
        builder.Services.AddCors(options => {
            options.AddPolicy("BlazorWebAppMovieAPI", policy => 
            {
                policy.WithOrigins("https://localhost:7168")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                      
            });
        });

        builder.Services.AddDbContext<MovieAPIContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddScoped<IMovieRepository, MovieRepository>();
        builder.Services.AddScoped<IActorRepository, ActorRepository>();
        builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IServiceManager, ServiceManager>();

        // Add services to the container.
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler =
                    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            }).AddNewtonsoftJson();

        builder.Services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        })
            .AddApiExplorer(options => {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails(options => {
            options.CustomizeProblemDetails = context => {
                context.ProblemDetails.Extensions["traceId"] = 
                    context.HttpContext.TraceIdentifier;
            };
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddSwaggerGen(options => { 
            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            options.IncludeXmlComments(
                Path.Combine(AppContext.BaseDirectory, xmlFilename));

            options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
            {
                Title = "Movie API",
                Version = "v1"
            });
            options.SwaggerDoc("v2", new Microsoft.OpenApi.OpenApiInfo
            {
                Title = "Movie API",
                Version = "v2"
            });
        });

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MovieAPIContext>();
            DbSeeder.Initialize(context);
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            //app.MapOpenApi();

            app.UseSwagger();
            app.UseSwaggerUI(options => {
                options.SwaggerEndpoint("v1/swagger.json", "Movie API v1");
                options.SwaggerEndpoint("v2/swagger.json", "Movie API v2");
            });
        }

        app.UseExceptionHandler();

        app.UseCors("BlazorWebAppMovieAPI");

        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }

    //static NewtonsoftJsonPatchInputFormatter GetJsonPatchInputFormatter()
    //{
    //    var builder = new ServiceCollection()
    //        .AddLogging()
    //        .AddMvc()
    //        .AddNewtonsoftJson()
    //        .Services.BuildServiceProvider();

    //    return builder
    //        .GetRequiredService<IOptions<MvcOptions>>()
    //        .Value
    //        .InputFormatters
    //        .OfType<NewtonsoftJsonPatchInputFormatter>()
    //        .First();
    //}
}
