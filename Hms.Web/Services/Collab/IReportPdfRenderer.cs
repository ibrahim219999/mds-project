using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public interface IReportPdfRenderer
{
    byte[] Render(ReportViewModel report);
}
