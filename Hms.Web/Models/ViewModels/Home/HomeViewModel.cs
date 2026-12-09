using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Home;

public class HomeViewModel
{
    public int NoticeCount { get; set; }
    public int ClassICount { get; set; }
    public int OngoingCount { get; set; }
    public int MyReviewCount { get; set; }
    public int SharedWithMeCount { get; set; }

    public List<HomeReviewItem> Reviews { get; set; } = new();
}

public record HomeReviewItem(int Id, string Title, string Device, ReviewStatus Status, DateTime When);
