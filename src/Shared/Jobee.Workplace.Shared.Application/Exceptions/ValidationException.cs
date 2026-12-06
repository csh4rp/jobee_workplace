using Jobee.Workplace.Shared.Contracts.Errors;

namespace Jobee.Workplace.Shared.Application.Exceptions;

public sealed class ValidationException : Exception
{
    public ValidationException(params MemberError[] memberErrors) :
        base("One or more validation errors occurred.") => Errors = memberErrors;

    public string Code => "VALIDATION_ERROR";

    public IReadOnlyList<MemberError> Errors { get; }
}
