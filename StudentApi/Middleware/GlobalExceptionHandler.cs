    using System.Net;
    using System.Text.Json;
    using Microsoft.AspNetCore.Mvc;
    using StudentApi.Models;

    namespace StudentApi.Middleware
    {
        public class GlobalExceptionHandler
        {
            private readonly RequestDelegate _next;
            private readonly ILogger<GlobalExceptionHandler> _logger;

            public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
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
                catch (ArgumentException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Invalid request: {Message}",
                        ex.Message);

                    context.Response.StatusCode =
                        (int)HttpStatusCode.BadRequest;

                    context.Response.ContentType = "application/json";

                    var response = new ErrorResponse
                    {
                        Status = 400,
                        Message = ex.Message
                    };

                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(response));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Da xay ra loi khong mong muon");

                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    context.Response.ContentType = "application/json";

                    var response = new ErrorResponse
                    {
                        Status = 500,
                        Message = "Da xay ra loi trong server",
                        Errors = ex.Message
                    };

                    await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                }
            }
        }
    }
