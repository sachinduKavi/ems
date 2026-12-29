using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using Shared.Contacts.Dtos;

namespace Shared.Middlewares;

public class ErrorHandlingMiddleware(RequestDelegate next)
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
            await WriteErrorAsync(context, statusCode, message, data);
        }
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