using Hms.Web.Models.ViewModels.Collab;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Hms.Web.Services.Collab;

/// <summary>QuestPDF implementation of the report PDF. Declares the free Community licence once, before the first document.</summary>
public class ReportPdfRenderer : IReportPdfRenderer
{
    static ReportPdfRenderer() => QuestPDF.Settings.License = LicenseType.Community;

    public byte[] Render(ReportViewModel report)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(style => style.FontSize(10));
                page.Header().Column(column =>
                {
                    column.Item().Text("Risk review report").FontSize(20).SemiBold();
                    column.Item().Text(report.Title).FontSize(14);
                });
                page.Content().PaddingVertical(10).Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text($"Device under review: {report.Device}");
                    column.Item().Text($"Status: {report.Status}   Prepared by: {report.PreparedBy}");
                    column.Item().Text($"Shared with: {(report.SharedWith.Count == 0 ? "nobody" : string.Join(", ", report.SharedWith))}");
                    column.Item().Text($"Generated: {CollabFormat.Utc(report.GeneratedAt)}");

                    column.Item().PaddingTop(6).Text("Findings").FontSize(13).SemiBold();
                    column.Item().Text(string.IsNullOrWhiteSpace(report.Findings) ? "No findings recorded." : report.Findings);

                    column.Item().PaddingTop(6).Text("Summary").FontSize(13).SemiBold();
                    column.Item().Text($"{report.TotalNotices} notices: {report.HighCount} high, {report.MediumCount} medium, {report.LowCount} low, {report.NotRatedCount} not rated.");

                    column.Item().PaddingTop(6).Text("Notices").FontSize(13).SemiBold();
                    foreach (var notice in report.Notices)
                    {
                        column.Item().Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(6).Column(card =>
                        {
                            card.Item().Text($"{notice.RecallNumber}  |  {notice.TradeName}").SemiBold();
                            card.Item().Text($"{CollabFormat.ClassText(notice.RecallClass)}  |  Relevance: {CollabFormat.RelevanceText(notice.Relevance)}  |  Firm: {notice.FirmName}");
                            card.Item().Text($"Reason: {notice.RecallReason}");
                            if (!string.IsNullOrWhiteSpace(notice.EmployeeComment))
                            {
                                card.Item().Text($"Comment: {notice.EmployeeComment}").Italic();
                            }
                        });
                    }
                });
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("ANDtr - page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }
}
