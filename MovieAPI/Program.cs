using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Movie.Core.DomainContracts;
using Movie.Data.Context;
using Movie.Data.Repositories;
using Movie.Data.Seeder;
using Movie.Service.Contracts;
using Movie.Services;
using MovieAPI.Middleware;
using System.Reflection;
using System.Text;
using System.Text.Json;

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

        // Adds CORS policy to allow requests from the specified origin (Blazor Web App) with any header and method.
        builder.Services.AddCors(options => {
            options.AddPolicy("BlazorWebAppMovieAPI", policy => 
            {
                policy.WithOrigins("https://localhost:7168")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                      
            });
        });

        // Adds the database context and repositories to the service collection, allowing for dependency injection of these services throughout the application.
        var connectionString = builder.Configuration.GetConnectionString("MovieAPIContext") ?? throw new InvalidOperationException("Connection string 'MovieAPIContext' not found.");
        builder.Services.AddDbContext<MovieAPIContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddScoped<IMovieRepository, MovieRepository>();
        builder.Services.AddScoped<IActorRepository, ActorRepository>();
        builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IServiceManager, ServiceManager>();

        // Adds controllers with JSON options to handle reference cycles and use Newtonsoft.Json for JSON serialization.
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler =
                    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            }).AddNewtonsoftJson();

        // Adds Api-versioning to the application with default version set to 1.0.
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

        // Adds global exception handling and problem details middleware to the application.
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails(options => {
            options.CustomizeProblemDetails = context => {
                context.ProblemDetails.Extensions["traceId"] = 
                    context.HttpContext.TraceIdentifier;
            };
        });

        // Adds Swagger/OpenAPI support to the application for API documentation and testing.
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen(options => {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token here to become authorized"
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
            });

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

        // Adds JWT Authentication to the application with token validation parameters based on configuration settings.
        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"] ?? string.Empty);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

        var app = builder.Build();

        // Seeds the database with initial data by creating a scope and calling the DbSeeder.Initialize method.
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MovieAPIContext>();
            DbSeeder.Initialize(context);
        }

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
