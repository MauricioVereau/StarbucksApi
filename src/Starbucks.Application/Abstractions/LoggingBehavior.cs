using Core.mediatOR.Contracts;
using Core.MediatOR.Contracts;
using Microsoft.Extensions.Logging;

namespace Starbucks.Application.Abstractions;

public class LoggingBehavior<TRequest, TResponse> : IPipeLineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{

    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        _logger.LogInformation("Empezando la operación/consula {RequestName}", typeof(TRequest).Name);
        var response = await next();
        _logger.LogInformation("Terminando la operación/consula {RequestName}", typeof(TRequest).Name);
        return response;
    }
}
