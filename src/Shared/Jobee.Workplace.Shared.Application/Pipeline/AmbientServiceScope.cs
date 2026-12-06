using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;

namespace Jobee.Workplace.Shared.Application.Pipeline;

/// <summary>Tracks the DI scope of the operation currently running (an HTTP request),
/// so Brighter handlers resolve from it instead of a scope of their own.</summary>
/// <remarks>Without this, handlers would get their own <c>DbContext</c> and a blank operation and identity
/// context. Entry points (currently <c>AmbientScopeMiddleware</c>) call <see cref="Enter"/> once their scope
/// is set up.</remarks>
public static class AmbientServiceScope
{
    private static readonly AsyncLocal<IServiceProvider?> Current = new();

    /// <summary>Makes <paramref name="services"/> the ambient scope until the returned handle is disposed.</summary>
    public static IDisposable Enter(IServiceProvider services)
    {
        var previous = Current.Value;
        Current.Value = services;
        return new Exit(previous);
    }

    internal static IServiceProvider? Services => Current.Value;

    private sealed class Exit(IServiceProvider? previous) : IDisposable
    {
        public void Dispose() => Current.Value = previous;
    }
}

/// <summary>Offers <see cref="AmbientServiceScope"/> to Brighter.</summary>
internal sealed class AmbientScopeProvider : IAmAScopeProvider
{
    public IAmAScope? GetAmbient(ScopeAffinity affinity) =>
        affinity == ScopeAffinity.JoinAmbient && AmbientServiceScope.Services is { } services
            ? new BorrowedScope(services)
            : null;

    /// <summary>The entry point owns the scope, so Brighter must not dispose it.</summary>
    private sealed class BorrowedScope(IServiceProvider services) : IAmAServiceProviderScope
    {
        public IServiceProvider Services { get; } = services;

        public void Dispose()
        {
        }

        public ValueTask DisposeAsync() => default;
    }
}
