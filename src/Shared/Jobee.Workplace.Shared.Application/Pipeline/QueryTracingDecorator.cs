using Jobee.Workplace.Shared.Application.Tracing;
using Microsoft.Extensions.Logging;
using Paramore.Darker;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Darker decorator behind <see cref="QueryTracingAttribute"/>.</summary>
/// <remarks>Darker closes decorators over <c>IQuery&lt;TResult&gt;</c>, not the concrete query type,
/// so the operation name comes from the query instance.</remarks>
internal sealed class QueryTracingDecorator<TQuery, TResult> : IQueryHandlerDecorator<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    private readonly IOperationContextAccessor _operationContextAccessor;
    private readonly ILogger<QueryTracingDecorator<TQuery, TResult>> _logger;

    public QueryTracingDecorator(IOperationContextAccessor operationContextAccessor,
        ILogger<QueryTracingDecorator<TQuery, TResult>> logger)
    {
        _operationContextAccessor = operationContextAccessor;
        _logger = logger;
    }

    public IQueryContext Context { get; set; } = null!;

    public void InitializeFromAttributeParams(object[] attributeParams)
    {
    }

    public TResult Execute(TQuery query, Func<TQuery, TResult> next, Func<TQuery, TResult> fallback) =>
        throw new NotSupportedException("Queries are async only; use IQueryProcessor.ExecuteAsync.");

    public async Task<TResult> ExecuteAsync(TQuery query,
        Func<TQuery, CancellationToken, Task<TResult>> next,
        Func<TQuery, CancellationToken, Task<TResult>> fallback,
        CancellationToken cancellationToken = default)
    {
        TResult result = default!;

        await RequestTracing.ExecuteAsync(query.GetType(), _operationContextAccessor, _logger,
            async () => result = await next(query, cancellationToken));

        return result;
    }
}
