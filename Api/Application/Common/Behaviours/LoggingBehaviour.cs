using MediatR;
using Microsoft.Extensions.Logging;

namespace Api.Application.Common.Behaviours;

public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("Iniciando request {RequestName}", requestName);

        try
        {
            var response = await next();

            _logger.LogInformation("Request {RequestName} finalizado correctamente", requestName);

            return response;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Request {RequestName} finalizo con error", requestName);
            throw;
        }
    }
}
