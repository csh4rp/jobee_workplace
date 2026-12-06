using Jobee.Workplace.Shared.Application.Tracing;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Brighter decorator behind <see cref="RequestTracingAttribute"/>.</summary>
internal sealed class RequestTracingHandlerAsync<TRequest> : RequestHandlerAsync<TRequest> where TRequest : class, IRequest
{
    private readonly IOperationContextAccessor _operationContextAccessor;
    private readonly ILogger<RequestTracingHandlerAsync<TRequest>> _logger;

    public RequestTracingHandlerAsync(IOperationContextAccessor operationContextAccessor,
        ILogger<RequestTracingHandlerAsync<TRequest>> logger)
    {
        _operationContextAccessor = operationContextAccessor;
        _logger = logger;
    }

    public override async Task<TRequest> HandleAsync(TRequest command, CancellationToken cancellationToken = default)
    {
        var result = command;

        await RequestTracing.ExecuteAsync(command.GetType(), _operationContextAccessor, _logger,
            async () => result = await base.HandleAsync(command, cancellationToken));

        return result;
    }
}
