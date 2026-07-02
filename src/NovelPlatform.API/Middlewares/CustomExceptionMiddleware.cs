using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NovelPlatform.Domain.Exceptions;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace NovelPlatform.API.Middlewares
{
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionMiddleware> _logger;

        public CustomExceptionMiddleware(RequestDelegate next, ILogger<CustomExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred during request execution.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = StatusCodes.Status500InternalServerError;
            var errorCode = ErrorCode.InternalServerError;
            var message = "An unexpected error occurred.";

            switch (exception)
            {
                case BusinessException bizEx:
                    statusCode = StatusCodes.Status400BadRequest;
                    errorCode = bizEx.ErrorCode;
                    message = bizEx.Message;
                    break;

                case DbUpdateConcurrencyException:
                    statusCode = StatusCodes.Status409Conflict;
                    errorCode = ErrorCode.ConcurrencyError;
                    message = "Concurrency conflict occurred. Your balance might have changed. Please retry.";
                    break;

                case UnauthorizedAccessException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    errorCode = ErrorCode.UnAuthorized;
                    message = "You are not authorized to perform this action.";
                    break;
            }

            context.Response.StatusCode = statusCode;

            var responsePayload = new
            {
                isSuccess = false,
                error = new
                {
                    code = errorCode,
                    message = message
                }
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(responsePayload, jsonOptions));
        }
    }
}
