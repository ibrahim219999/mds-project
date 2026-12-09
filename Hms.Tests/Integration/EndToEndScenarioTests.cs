using System.Net;
using System.Text.RegularExpressions;

namespace Hms.Tests.Integration;

public class EndToEndScenarioTests : IClassFixture<HmsAppFactory>
{
    private const string Employee = "employee@andtr.test";
    private const string Customer1 = "customer1@acme-hospital.test";
    private const string Customer2 = "customer2@zenmed.test";

    private readonly HmsAppFactory _factory;

    public EndToEndScenarioTests(HmsAppFactory factory) => _factory = factory;

    [Fact]
    public async Task FullScenario_EmployeeSharesReview_CustomerCommentsAndAccessIsEnforced()
    {
        var employee = _factory.NewClient();
        var customer1 = _factory.NewClient();
        var customer2 = _factory.NewClient();

        Assert.Equal(HttpStatusCode.Redirect, (await employee.LoginAsync(Employee)).StatusCode);
        var results = await employee.GetHtmlAsync("/Search?q=tracheal");
        var noticeIds = Regex.Matches(results, @"/Notices/Details/(\d+)")
            .Select(m => m.Groups[1].Value).Distinct().Take(3).ToList();
        Assert.Equal(3, noticeIds.Count);

        var created = await employee.PostAsync("/Reviews/Create", "/Reviews/Create",
            ("Title", "E2E tracheal review"), ("DeviceUnderReview", "Tracheal tube cuff"), ("Description", "Created by the end-to-end test"));
        var reviewId = Regex.Match(AppClient.Location(created) ?? string.Empty, @"/Reviews/Details/(\d+)").Groups[1].Value;
        Assert.NotEmpty(reviewId);

        var detailsUrl = "/Reviews/Details/" + reviewId;
        var add = noticeIds.Select(id => ("NoticeIds", id)).Prepend(("ReviewId", reviewId)).ToArray();
        Assert.Equal(HttpStatusCode.Redirect, (await employee.PostAsync("/Reviews/AddNotices", detailsUrl, add)).StatusCode);

        var firstNotice = noticeIds[0];
        await employee.PostAsync($"/Reviews/UpdateNotice/{reviewId}?noticeId={firstNotice}", detailsUrl,
            ("Relevance", "High"), ("EmployeeComment", "Seal failure matches our device"));
        await employee.PostAsync($"/Reviews/SaveFindings/{reviewId}", detailsUrl, ("Findings", "Overall risk is high for this cuff."));
        var details = await employee.GetHtmlAsync(detailsUrl);
        Assert.Contains("Seal failure matches our device", details);
        Assert.Contains("Overall risk is high", details);

        var shareUrl = $"/Share/Manage/{reviewId}";
        Assert.Equal(HttpStatusCode.Redirect,
            (await employee.PostAsync("/Share/Add", shareUrl, ("reviewId", reviewId), ("customerId", "cust-0001"))).StatusCode);

        await customer1.LoginAsync(Customer1);
        Assert.Contains("E2E tracheal review", await customer1.GetHtmlAsync("/Portal"));
        var portalReview = await customer1.GetHtmlAsync("/Portal/Review/" + reviewId);
        Assert.Contains("Seal failure matches our device", portalReview);
        var commented = await customer1.PostAsync($"/Portal/Review/{reviewId}/Comment", "/Portal/Review/" + reviewId,
            ("NewComment.Text", "Please confirm the affected lot numbers."));
        Assert.Equal(HttpStatusCode.Redirect, commented.StatusCode);
        Assert.Contains("Please confirm the affected lot numbers.", await customer1.GetHtmlAsync("/Portal/Review/" + reviewId));

        await customer2.LoginAsync(Customer2);
        Assert.Equal(HttpStatusCode.NotFound, (await customer2.GetAsync("/Portal/Review/" + reviewId)).StatusCode);
        Assert.DoesNotContain("E2E tracheal review", await customer2.GetHtmlAsync("/Portal"));

        var feedbackUrl = $"/Feedback/Review/{reviewId}";
        Assert.Contains("Please confirm the affected lot numbers.", await employee.GetHtmlAsync(feedbackUrl));
        Assert.Equal(HttpStatusCode.Redirect,
            (await employee.PostAsync($"/Feedback/Review/{reviewId}/Reply", feedbackUrl, ("Reply.Text", "Lots 1234 and 5678 are affected."))).StatusCode);
        Assert.Contains("Lots 1234 and 5678", await customer1.GetHtmlAsync("/Portal/Review/" + reviewId));

        var report = await employee.GetHtmlAsync($"/Report/Review/{reviewId}");
        Assert.Contains("E2E tracheal review", report);
        var pdf = await employee.GetAsync($"/Report/Pdf/{reviewId}");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        var bytes = await pdf.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));

        var manage = await employee.GetHtmlAsync(shareUrl);
        var shareId = Regex.Match(manage, "name=\"shareId\" value=\"(\\d+)\"").Groups[1].Value;
        Assert.NotEmpty(shareId);
        await employee.PostAsync("/Share/Revoke", shareUrl, ("reviewId", reviewId), ("shareId", shareId));
        Assert.Equal(HttpStatusCode.NotFound, (await customer1.GetAsync("/Portal/Review/" + reviewId)).StatusCode);
    }
}
