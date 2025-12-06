using System.Text.Json;
using System.Text.Json.Serialization;
using Identity.API.Responses;
using Microsoft.AspNetCore.Http;
using Shared.Errors;

namespace Identity.API.Middlewares;

public class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;

    public GlobalExceptionHandler(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var error = ErrorBuilder.CreateServer(ex.Message, ex.StackTrace ?? "Internal Server Error");
            var errorObject = new
            {
                message = error.Message,
                detail = error.Detail,
                type = error.Type.ToString(),
                fields = error.Fields.Any() ? error.Fields : null
            };
            var response = new
            {
                Message = "Виникла помилка під час виконання запиту",
                IsSuccess = false,
                Error = errorObject
            };

            if (!context.Response.HasStarted)
            {
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(response, new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() },
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });
            }
            else
            {
               
            }
        }
    }
}