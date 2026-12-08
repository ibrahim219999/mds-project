namespace Hms.Web.Services.Research;

/// <summary>Why a service operation did or did not succeed. Controllers map this to a page or a message.</summary>
public enum OperationStatus
{
    Success,
    NotFound,
    Duplicate,
    Invalid,
    Failed
}

/// <summary>Result of a business operation, with a message that is safe to show to the employee.</summary>
public sealed class OperationResult
{
    private OperationResult(OperationStatus status, string message, int? id)
    {
        Status = status;
        Message = message;
        Id = id;
    }

    public OperationStatus Status { get; }
    public string Message { get; }

    /// <summary>The id of the record created, when the operation creates one.</summary>
    public int? Id { get; }

    public bool Succeeded => Status == OperationStatus.Success;

    public static OperationResult Success(string message = "", int? id = null) => new(OperationStatus.Success, message, id);

    public static OperationResult NotFound() => new(OperationStatus.NotFound, "That item could not be found.", null);

    public static OperationResult Duplicate(string message) => new(OperationStatus.Duplicate, message, null);

    public static OperationResult Invalid(string message) => new(OperationStatus.Invalid, message, null);

    public static OperationResult Failed(string message) => new(OperationStatus.Failed, message, null);
}
