using DeveloperCodePairing.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DeveloperCodePairing.Api.Exceptions;

/// <summary>
/// Global exception handler for web layer.
/// Implements IExceptionHandler for .NET 9.0 compatibility.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <summary>
    /// Tries to handle the exception asynchronously
    /// </summary>
    /// <param name="httpContext">The HTTP context</param>
    /// <param name="exception">The exception to handle</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>True if the exception was handled, false otherwise</returns>
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An unhandled exception occurred: {Message}",
            exception.Message);

        var problemDetails = CreateProblemDetails(exception, httpContext.Request.Path);

        httpContext.Response.Clear();
        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        return WriteProblemDetailsAsync(httpContext, problemDetails, cancellationToken);
    }

    private static async ValueTask<bool> WriteProblemDetailsAsync(
        HttpContext httpContext,
        Microsoft.AspNetCore.Mvc.ProblemDetails problemDetails,
        CancellationToken cancellationToken)
    {
        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }

    private static Microsoft.AspNetCore.Mvc.ProblemDetails CreateProblemDetails(Exception exception, string instance)
    {
        return exception switch
        {
            OrderNotFoundException => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "OrderNotFound",
                Detail = exception.Message,
                Instance = instance,
                Type = "https://httpstatuses.com/404"
            },
            ValidationException => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "ValidationError",
                Detail = exception.Message,
                Instance = instance,
                Type = "https://httpstatuses.com/400"
            },
            UnauthorizedAccessException => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = exception.Message,
                Instance = instance,
                Type = "https://httpstatuses.com/401"
            },
            ArgumentException => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "ArgumentError",
                Detail = exception.Message,
                Instance = instance,
                Type = "https://httpstatuses.com/400"
            },
            InvalidOperationException => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "InvalidOperation",
                Detail = exception.Message,
                Instance = instance,
                Type = "https://httpstatuses.com/409"
            },
            _ => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "InternalServerError",
                Detail = "An unexpected error occurred. Please try again later.",
                Instance = instance,
                Type = "https://httpstatuses.com/500"
            }
        };
    }
}

/// <summary>
/// Extension methods to register the global exception handler
/// </summary>
public static class ExceptionHandlerExtensions
{
    /// <summary>
    /// Adds the global exception handler to the service collection
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddGlobalExceptionHandler(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }

    /// <summary>
    /// Uses the global exception handler in the application pipeline
    /// </summary>
    /// <param name="builder">The application builder</param>
    /// <returns>The application builder for chaining</returns>
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        builder.UseExceptionHandler(options => { });
        return builder;
    }
}