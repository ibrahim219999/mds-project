using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Turns report data into PDF bytes.</summary>
public interface IReportPdfRenderer
{
    byte[] Render(ReportViewModel report);
}
