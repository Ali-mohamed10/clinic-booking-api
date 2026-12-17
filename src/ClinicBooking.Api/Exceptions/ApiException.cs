namespace ClinicBooking.Api.Exceptions;

/// <summary>Base type for failures the API knows how to translate into a status code and a ProblemDetails body.</summary>
public class ApiException : Exception
{
    public ApiException(int statusCode, string title, string message) : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }
    public string Title { get; }
}

public sealed class NotFoundException : ApiException
{
    public NotFoundException(string what, object id)
        : base(StatusCodes.Status404NotFound, "Not found", $"{what} with id '{id}' was not found.")
    {
    }

    public NotFoundException(string message)
        : base(StatusCodes.Status404NotFound, "Not found", message)
    {
    }
}

public sealed class ConflictException : ApiException
{
    public ConflictException(string message) : base(StatusCodes.Status409Conflict, "Conflict", message)
    {
    }
}

/// <summary>A request that is well formed but breaks a business rule (wrong slot, past date, already started).</summary>
public sealed class BusinessRuleException : ApiException
{
    public BusinessRuleException(string message) : base(StatusCodes.Status400BadRequest, "Business rule violated", message)
    {
    }
}

public sealed class ForbiddenException : ApiException
{
    public ForbiddenException(string message) : base(StatusCodes.Status403Forbidden, "Forbidden", message)
    {
    }
}

public sealed class UnauthorizedException : ApiException
{
    public UnauthorizedException(string message) : base(StatusCodes.Status401Unauthorized, "Unauthorized", message)
    {
    }
}
