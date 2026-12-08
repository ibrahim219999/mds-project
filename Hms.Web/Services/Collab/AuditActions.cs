namespace Hms.Web.Services.Collab;

/// <summary>The audit log action names written by the Collaboration services.</summary>
public static class AuditActions
{
    public const string ShareCreated = "ShareCreated";
    public const string ShareRevoked = "ShareRevoked";
    public const string ReviewViewed = "ReviewViewed";
    public const string CommentAdded = "CommentAdded";
    public const string ReplyAdded = "ReplyAdded";
    public const string ReportGenerated = "ReportGenerated";
    public const string CustomerRegistered = "CustomerRegistered";
    public const string CustomerCreated = "CustomerCreated";
}
