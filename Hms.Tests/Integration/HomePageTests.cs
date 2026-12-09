using System.Net;

namespace Hms.Tests.Integration;

public class HomePageTests : IClassFixture<HmsAppFactory>
{
    private readonly HmsAppFactory _factory;

    public HomePageTests(HmsAppFactory factory) => _factory = factory;

    [Fact]
    public async Task Anonymous_SeesLoginCallToAction_AndNoDatasetNumbers()
    {
        var html = await _factory.NewClient().GetHtmlAsync("/");

        Assert.Contains("href=\"/Account/Login\"", html);
        Assert.DoesNotContain("Recall notices in the dataset", html);
    }

    [Fact]
    public async Task Employee_SeesDatasetStatistics_AndOwnRecentReviews()
    {
        var employee = _factory.NewClient();
        await employee.LoginAsync("employee@andtr.test");

        var html = await employee.GetHtmlAsync("/");

        Assert.Contains("Recall notices in the dataset", html);
        Assert.Contains("Recently updated reviews", html);
        Assert.Contains("Demo: infusion pump shared review", html);
    }

    [Fact]
    public async Task Customer_SeesOnlyReviewsSharedWithThem()
    {
        var customer1 = _factory.NewClient();
        var customer2 = _factory.NewClient();
        await customer1.LoginAsync("customer1@acme-hospital.test");
        await customer2.LoginAsync("customer2@zenmed.test");

        var html1 = await customer1.GetHtmlAsync("/");
        var html2 = await customer2.GetHtmlAsync("/");

        Assert.Contains("Demo: infusion pump shared review", html1);
        Assert.DoesNotContain("Demo: private draft review", html1);
        Assert.DoesNotContain("Recall notices in the dataset", html1);
        Assert.DoesNotContain("Demo: infusion pump shared review", html2);
        Assert.Contains("Nothing has been shared with you yet", html2);
    }

    [Fact]
    public async Task ErrorPage_RendersFriendlyMessage()
    {
        var response = await _factory.NewClient().GetAsync("/Home/Error");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Something went wrong", await response.Content.ReadAsStringAsync());
    }
}
