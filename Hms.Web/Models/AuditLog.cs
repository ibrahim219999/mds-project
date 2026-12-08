namespace Hms.Web.Models;

/// <summary>Record of a security-relevant action (share, revoke, view, comment). Deliberately has no foreign keys so it survives deletions.</summary>
public class AuditLog
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public int? ReviewId { get; set; }
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
