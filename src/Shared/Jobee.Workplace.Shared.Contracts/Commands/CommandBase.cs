using System.Text.Json.Serialization;
using Paramore.Brighter;

namespace Jobee.Workplace.Shared.Contracts.Commands;

/// <summary>Base for commands dispatched through Brighter's command processor.</summary>
/// <remarks>Brighter's own <see cref="Command"/> is a class, so records cannot derive from it.
/// The Brighter message ids are excluded from JSON so they are not bound from request bodies
/// or shown in Swagger.</remarks>
public abstract record CommandBase : ICommand
{
    [JsonIgnore]
    public Id Id { get; set; } = Id.Random();

    [JsonIgnore]
    public Id? CorrelationId { get; set; }
}
