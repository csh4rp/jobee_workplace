using Paramore.Brighter;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Logs and traces a Brighter command as an operation. Put it on the handler's <c>HandleAsync</c>,
/// normally as step 1 so it wraps everything else.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequestTracingAttribute(int step) : RequestHandlerAttribute(step, HandlerTiming.Before)
{
    public override Type GetHandlerType() => typeof(RequestTracingHandlerAsync<>);
}
