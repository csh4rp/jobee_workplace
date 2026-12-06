using Jobee.Workplace.Shared.Application.DataAccess;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Brighter decorator behind <see cref="TransactionalAttribute"/>.</summary>
internal sealed class TransactionalHandlerAsync<TRequest> : RequestHandlerAsync<TRequest> where TRequest : class, IRequest
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TransactionalHandlerAsync<TRequest>> _logger;

    public TransactionalHandlerAsync(IUnitOfWork unitOfWork, ILogger<TransactionalHandlerAsync<TRequest>> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<TRequest> HandleAsync(TRequest command, CancellationToken cancellationToken = default)
    {
        var requestName = command.GetType().Name;

        await using var scope = await _unitOfWork.BeginScopeAsync(cancellationToken);
        _logger.TransactionStarted(requestName);

        var result = await base.HandleAsync(command, cancellationToken);

        await scope.CommitAsync(cancellationToken);
        _logger.TransactionCompleted(requestName);

        return result;
    }
}
