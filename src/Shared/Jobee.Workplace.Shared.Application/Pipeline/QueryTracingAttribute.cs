using Paramore.Darker.Attributes;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Logs and traces a Darker query as an operation. Put it on the handler's <c>ExecuteAsync</c>.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class QueryTracingAttribute(int step) : QueryHandlerAttribute(step)
{
    public override object[] GetAttributeParams() => [];

    public override Type GetDecoratorType() => typeof(QueryTracingDecorator<,>);
}
