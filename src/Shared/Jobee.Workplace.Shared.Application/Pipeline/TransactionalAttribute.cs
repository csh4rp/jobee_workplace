using Paramore.Brighter;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Runs the rest of a Brighter handler pipeline inside a unit-of-work transaction.
/// Put it on the handler's <c>HandleAsync</c>.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class TransactionalAttribute(int step) : RequestHandlerAttribute(step, HandlerTiming.Before)
{
    public override Type GetHandlerType() => typeof(TransactionalHandlerAsync<>);
}
