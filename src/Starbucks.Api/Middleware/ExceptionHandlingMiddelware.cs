using Starbucks.Application.Domain;

namespace Starbucks.Api.Middleware;

public class ExceptionHandlingMiddelware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddelware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddelware(RequestDelegate next, ILogger<ExceptionHandlingMiddelware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch(Exception e)
        {
            _logger.LogError(e, "Este error es una excepcion");

            if(e is Application.Exceptions.ValidationException validationEx)
            {
                context.Response.ContentType = "text/json";
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(validationEx.Errors);
                return;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            var error = new Error(
                "Unexpected Error",
                _env.IsDevelopment() ? e.ToString() : "Ha ocurrido un error inesperado"
            );

            await context.Response.WriteAsJsonAsync(error);
        }
    }
}
