namespace Jobee.Workplace.Shared.Application.Exceptions;

public class ConflictException : Exception
{
    public ConflictException(string message, string? reference = null) : base(message)
    {
        Reference = reference;
    }

    public string Code => "CONFLICT";

    public string? Reference { get; }
}