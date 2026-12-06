using Jobee.Workplace.Shared.Application.Pipeline;

namespace Jobee.Workplace.Shared.RestAPI.Middlewares;

/// <summary>Makes the request's DI scope the ambient scope, so Brighter handlers run in it.</summary>
internal sealed class AmbientScopeMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        using (AmbientServiceScope.Enter(context.RequestServices))
        {
            await next(context);
        }
    }
}
