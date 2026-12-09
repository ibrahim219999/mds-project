using System.ComponentModel.DataAnnotations;

namespace Hms.Web.Models.ViewModels.Collab;

public class CommentInputModel
{
    public int? NoticeId { get; set; }

    [Required(ErrorMessage = "Write a comment first.")]
    [StringLength(CommentRules.MaxLength, ErrorMessage = "A comment can be at most 2000 characters.")]
    public string Text { get; set; } = string.Empty;
}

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

public record NoticeOption(int Id, string Label);
