using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;

namespace Jobee.Workplace.Shared.RestAPI.Models;

[ExcludeFromCodeCoverage]
public class ConflictErrorResponse : ProblemDetails
{
    public ConflictErrorResponse(string instance, string traceId, string? reference)
    {
        Status = 409;
        Title = "A conflict occurred";
        Detail = "A conflict occurred";
        Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1";
        Instance = instance;
        TraceId = traceId;
        Timestamp = DateTimeOffset.UtcNow;
        Reference = reference;

    }
    
    public string TraceId { get; }
    
    public string? Reference { get; }

    public DateTimeOffset Timestamp { get; }
}