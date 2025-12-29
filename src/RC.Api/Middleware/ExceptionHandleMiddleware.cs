
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Net;
using System.Text.Json;

namespace RC.Api.Middleware
{
    // controla errores a traves de middleware
    public class ExceptionHandleMiddleare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandleMiddleare> _logger;
        private readonly IWebHostEnvironment _env;

        public ExceptionHandleMiddleare(
            RequestDelegate next, 
            ILogger<ExceptionHandleMiddleare> logger, 
            IWebHostEnvironment env)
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

                Log.Error(ex, "Unhandled exception processing request {Method} {Path} TraceId:{TraceId}", context.Request.Method, context.Request.Path, context.TraceIdentifier);
                _logger.LogError(ex, "Unhandled exception processing request {Method} {Path}", context.Request.Method, context.Request.Path);

                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                // para desarrollo muestro el detalle del error, para produccion un mensaje generico
                var detail = ex.ToString();
                var problem = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "Error interno del servidor",
                    Detail = detail,
                    Instance = context.Request.Path
                };

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problem, options));
            }
        }
    }
}