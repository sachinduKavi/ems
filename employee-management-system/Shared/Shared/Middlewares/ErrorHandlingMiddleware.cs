using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using Shared.Contacts.Dtos;

namespace Shared.Middlewares;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (statusCode, message, data) = MapException(ex);
            LogException(context, ex, statusCode);
            await WriteErrorAsync(context, statusCode, message, data);
        }
    }

    private void LogException(HttpContext context, Exception exception, int statusCode)
    {
        // Only unexpected failures need a stack trace.
        if (statusCode >= 500)
            logger.LogError(exception, "Unhandled exception for {RequestMethod} {RequestPath}",
                context.Request.Method, context.Request.Path);
        else
            logger.LogWarning("{RequestMethod} {RequestPath} rejected with {StatusCode}: {Reason}",
                context.Request.Method, context.Request.Path, statusCode, exception.Message);
    }

    private static (int StatusCode, string Message, object? Data) MapException(Exception exception) => exception switch
    {
        DuplicateWaitObjectException dup => (StatusCodes.Status409Conflict, dup.Message, dup.InnerException),
        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, exception.Message, (object?)null),
        KeyNotFoundException => (StatusCodes.Status404NotFound, exception.Message, (object?)null),
        ArgumentException => (StatusCodes.Status400BadRequest, exception.Message, (object?)null),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", (object?)null)
    };
    
    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message, object? data)
    {
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new ApiResponseDto(statusCode: statusCode, message, data));
    }

}