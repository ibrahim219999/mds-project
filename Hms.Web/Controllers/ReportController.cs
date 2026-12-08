using Hms.Web.Auth;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Printable HTML report and PDF download of one of the employee's reviews.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class ReportController : Controller
{
    private readonly IReportService _reports;

    public ReportController(IReportService reports) => _reports = reports;

    [HttpGet("Report/Review/{reviewId:int}")]
    public async Task<IActionResult> Review(int reviewId)
    {
        var model = await _reports.BuildAsync(reviewId, User.RequireUserId());
        return model == null ? this.NotFoundPage() : View(model);
    }

    [HttpGet("Report/Pdf/{reviewId:int}")]
    public async Task<IActionResult> Pdf(int reviewId)
    {
        var pdf = await _reports.GeneratePdfAsync(reviewId, User.RequireUserId());
        return pdf == null ? this.NotFoundPage() : File(pdf.Content, "application/pdf", pdf.FileName);
    }
}
