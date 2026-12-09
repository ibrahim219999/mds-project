using Hms.Web.Models.Enums;

namespace Hms.Web.Models;

public class Notice
{
    public int Id { get; set; }

    public string RecallNumber { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;
    public string ProductCodeName { get; set; } = string.Empty;
    public string RegulationNumber { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public RecallClass RecallClass { get; set; }
    public DateTime? ClassificationDate { get; set; }
    public DateTime? PostedDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public string FeiNumber { get; set; } = string.Empty;
    public string FirmName { get; set; } = string.Empty;
    public string RecallReason { get; set; } = string.Empty;

    public ICollection<ReviewNotice> ReviewNotices { get; set; } = new List<ReviewNotice>();
}
