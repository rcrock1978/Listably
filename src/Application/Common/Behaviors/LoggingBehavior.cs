using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestType = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();

        _logger.LogInformation("[PIPELINE] Handling {Request}", requestType);

        var response = await next();

        sw.Stop();
        _logger.LogInformation("[PIPELINE] Handled {Request} in {ElapsedMs}ms",
            requestType, sw.ElapsedMilliseconds);

        return response;
    }
}
