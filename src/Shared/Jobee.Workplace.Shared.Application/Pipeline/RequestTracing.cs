using System.Diagnostics;
using Jobee.Workplace.Shared.Application.Tracing;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Tracing logic shared by the Brighter and Darker tracing decorators.</summary>
internal static class RequestTracing
{
    public static async Task ExecuteAsync(Type requestType, IOperationContextAccessor operationContextAccessor,
        ILogger logger, Func<Task> next)
    {
        logger.OperationStarted(requestType.Name);

        var operationContext = operationContextAccessor.OperationContext;

        using var activity = TracingSources.Default.CreateActivity(requestType.Name, ActivityKind.Internal);
        activity?.Start();

        operationContext.OperationName = requestType.Name;

        await next();

        logger.OperationFinished(requestType.Name);
    }
}
