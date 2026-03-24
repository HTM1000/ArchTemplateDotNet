using MediatR;
using Microsoft.Extensions.Logging;

namespace ArchTemplateDotNet.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        logger.LogInformation("Executando request: {RequestName} {@Request}", requestName, request);

        try
        {
            var response = await next();
            logger.LogInformation("Request concluído: {RequestName}", requestName);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro no request: {RequestName}", requestName);
            throw;
        }
    }
}
