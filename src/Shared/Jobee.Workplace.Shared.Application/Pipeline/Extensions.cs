using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Darker;
using Paramore.Darker.AspNetCore;

namespace Jobee.Workplace.Shared.Application.Pipeline;

public static class Extensions
{
    public static IServiceCollection AddRequestPipeline(this IServiceCollection services, Assembly[] assemblies)
    {
        // Brighter's and Darker's own assembly scanning only picks up public handlers, so scan here instead.
        var types = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .ToList();

        // Commands: Brighter. Handlers are scoped and join the caller's scope (see AmbientServiceScope),
        // so they share its DbContext, operation context and identity context.
        services.AddBrighter(o =>
            {
                o.HandlerLifetime = ServiceLifetime.Scoped;
                o.DefaultScopeAffinity = ScopeAffinity.JoinAmbient;
            })
            .AsyncHandlers(registry =>
            {
                var registerAsync = typeof(IAmAnAsyncSubcriberRegistry).GetMethods()
                    .Single(m => m.Name == nameof(IAmAnAsyncSubcriberRegistry.RegisterAsync)
                                 && m.GetParameters().Length == 0);

                foreach (var (handler, handled) in ClosedImplementations(types, typeof(IHandleRequestsAsync<>)))
                {
                    registerAsync.MakeGenericMethod(handled[0], handler).Invoke(registry, null);
                }
            });

        services.AddSingleton<IAmAScopeProvider, AmbientScopeProvider>();
        services.AddScoped(typeof(RequestTracingHandlerAsync<>));
        services.AddScoped(typeof(TransactionalHandlerAsync<>));

        // Queries: Darker. A scoped query processor resolves handlers from the caller's scope directly.
        services.AddDarker(o =>
            {
                o.HandlerLifetime = ServiceLifetime.Scoped;
                o.QueryProcessorLifetime = ServiceLifetime.Scoped;
            })
            .AddHandlers(registry =>
            {
                foreach (var (handler, handled) in ClosedImplementations(types, typeof(IQueryHandler<,>)))
                {
                    registry.Register(handled[0], handled[1], handler);
                }
            })
            .RegisterDecorator(typeof(QueryTracingDecorator<,>));

        return services;
    }

    private static IEnumerable<(Type Handler, Type[] Arguments)> ClosedImplementations(IEnumerable<Type> types,
        Type openInterface) =>
        from t in types
        from i in t.GetInterfaces()
        where i.IsGenericType && i.GetGenericTypeDefinition() == openInterface
        select (t, i.GenericTypeArguments);
}
