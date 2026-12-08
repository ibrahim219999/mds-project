using System.ComponentModel.DataAnnotations;

namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>Input for a customer comment or an employee reply on a review (optionally about one notice).</summary>
public class CommentInputModel
{
    public int? NoticeId { get; set; }

    [Required(ErrorMessage = "Write a comment first.")]
    [StringLength(CommentRules.MaxLength, ErrorMessage = "A comment can be at most 2000 characters.")]
    public string Text { get; set; } = string.Empty;
}

/// <summary>One comment as displayed in a thread. Text is plain; the views HTML-encode it.</summary>
public record CommentItem(
    int Id,
    string AuthorName,
    string Organisation,
    string AuthorRole,
    string Text,
    DateTime CreatedAt,
    int? NoticeId,
    string? NoticeLabel,
    bool IsRead,
    bool IsMine);

/// <summary>A notice of the review that a comment can be attached to.</summary>
public record NoticeOption(int Id, string Label);
