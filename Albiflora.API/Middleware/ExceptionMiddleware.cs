using Albiflora.API.Models;
using Microsoft.Extensions.Hosting; // Нужно для проверки среды (Development/Production)
using System.Net;
using System.Text.Json;

namespace Albiflora.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Критическая ошибка: {Message}", ex.Message);

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = _env.IsDevelopment()
                    ? new ErrorResponse { Message = ex.Message, Detail = ex.StackTrace }
                    : new ErrorResponse { Message = "Произошла внутренняя ошибка на сервере.", ReferenceId = Guid.NewGuid().ToString() };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}