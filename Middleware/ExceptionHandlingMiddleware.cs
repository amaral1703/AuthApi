using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using AuthApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AuthApi.Middleware
{
    public sealed class ExceptionHandlingMiddleware
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ArgumentException ex)
            {
                await WriteProblemDetailsAsync(context, StatusCodes.Status400BadRequest, ex.Message, "validation_error", ex);
            }
            catch (InvalidCurrentPasswordException ex)
            {
                await WriteProblemDetailsAsync(context, StatusCodes.Status400BadRequest, ex.Message, "validation_error", ex);
            }
            catch (Exception ex)
            {
                await WriteProblemDetailsAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.", "server_error", ex);
            }
        }

        private async Task WriteProblemDetailsAsync(HttpContext context, int statusCode, string title, string type, Exception ex)
        {
            if (context.Response.HasStarted)
                throw ex;

            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", traceId);

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = type,
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = traceId;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem, SerializerOptions));
        }
    }
}
