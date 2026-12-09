using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public record ReportPdf(string FileName, byte[] Content);

public interface IReportService
{
    Task<ReportViewModel?> BuildAsync(int reviewId, string employeeId);

    Task<ReportPdf?> GeneratePdfAsync(int reviewId, string employeeId);
}
