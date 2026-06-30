using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Api.Application.Common.Behaviours;

public class TimerBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<TimerBehaviour<TRequest, TResponse>> _logger;

    public TimerBehaviour(ILogger<TimerBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            return await next();
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation("Request {RequestName} ejecutado en {ElapsedMilliseconds} ms", requestName, stopwatch.ElapsedMilliseconds);
        }
    }
}
