using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>A generated PDF file ready to be returned to the browser.</summary>
public record ReportPdf(string FileName, byte[] Content);

/// <summary>Builds the report of a risk review and its PDF.</summary>
public interface IReportService
{
    /// <summary>The report data, or null when the review is not the employee's.</summary>
    Task<ReportViewModel?> BuildAsync(int reviewId, string employeeId);

    /// <summary>Builds and renders the PDF and records the download in the audit log. Null when the review is not the employee's.</summary>
    Task<ReportPdf?> GeneratePdfAsync(int reviewId, string employeeId);
}
