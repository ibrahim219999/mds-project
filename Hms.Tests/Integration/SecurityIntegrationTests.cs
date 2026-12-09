using System.Net;
using System.Text.RegularExpressions;

namespace Hms.Tests.Integration;

public class SecurityIntegrationTests : IClassFixture<HmsAppFactory>
{
    private readonly HmsAppFactory _factory;

    public SecurityIntegrationTests(HmsAppFactory factory) => _factory = factory;

    [Theory]
    [InlineData("/Reviews")]
    [InlineData("/Search")]
    [InlineData("/Notices")]
    [InlineData("/Portal")]
    [InlineData("/Share/Manage/1")]
    [InlineData("/Users")]
    [InlineData("/Report/Pdf/1")]
    public async Task Anonymous_IsSentToLogin(string url)
    {
        var response = await _factory.NewClient().GetAsync(url);

        Assert.True(AppClient.IsRedirectTo(response, "/Account/Login"), url + " -> " + response.StatusCode + " " + AppClient.Location(response));
    }

    [Theory]
    [InlineData("/Reviews")]
    [InlineData("/Search")]
    [InlineData("/Notices")]
    [InlineData("/Share/Manage/1")]
    [InlineData("/Users")]
    [InlineData("/Feedback")]
    [InlineData("/Report/Review/1")]
    public async Task Customer_IsDeniedEmployeePages(string url)
    {
        var customer = _factory.NewClient();
        await customer.LoginAsync("customer1@acme-hospital.test");

        var response = await customer.GetAsync(url);

        Assert.True(AppClient.IsRedirectTo(response, "/Account/AccessDenied"), url + " -> " + response.StatusCode);
    }

    [Fact]
    public async Task Employee_IsDeniedCustomerPortal()
    {
        var employee = _factory.NewClient();
        await employee.LoginAsync("employee@andtr.test");

        var response = await employee.GetAsync("/Portal");

        Assert.True(AppClient.IsRedirectTo(response, "/Account/AccessDenied"));
    }

    [Fact]
    public async Task Customer_OnlySeesReviewsSharedWithThem_ByListAndByUrl()
    {
        var customer1 = _factory.NewClient();
        var customer2 = _factory.NewClient();
        await customer1.LoginAsync("customer1@acme-hospital.test");
        await customer2.LoginAsync("customer2@zenmed.test");

        var sharedIds = Regex.Matches(await customer1.GetHtmlAsync("/Portal"), @"/Portal/Review/(\d+)")
            .Select(m => m.Groups[1].Value).Distinct().ToList();
        Assert.NotEmpty(sharedIds);
        Assert.Empty(Regex.Matches(await customer2.GetHtmlAsync("/Portal"), @"/Portal/Review/(\d+)"));

        for (var id = 1; id <= 20; id++)
        {
            var expected1 = sharedIds.Contains(id.ToString()) ? HttpStatusCode.OK : HttpStatusCode.NotFound;
            Assert.Equal(expected1, (await customer1.GetAsync("/Portal/Review/" + id)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await customer2.GetAsync("/Portal/Review/" + id)).StatusCode);
        }
    }

    [Fact]
    public async Task PostWithoutAntiForgeryToken_IsRejected()
    {
        var employee = _factory.NewClient();
        await employee.LoginAsync("employee@andtr.test");

        var response = await employee.PostWithoutTokenAsync("/Reviews/Create", ("Title", "No token"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ScriptInComment_IsHtmlEncodedWhenDisplayed()
    {
        var customer = _factory.NewClient();
        await customer.LoginAsync("customer1@acme-hospital.test");
        var reviewId = Regex.Match(await customer.GetHtmlAsync("/Portal"), @"/Portal/Review/(\d+)").Groups[1].Value;
        var pageUrl = "/Portal/Review/" + reviewId;

        await customer.PostAsync(pageUrl + "/Comment", pageUrl, ("NewComment.Text", "<script>alert('x')</script>"));
        var html = await customer.GetHtmlAsync(pageUrl);

        Assert.DoesNotContain("<script>alert('x')</script>", html);
        Assert.Contains("&lt;script&gt;alert(", html);
    }

    [Fact]
    public async Task OverlongComment_IsRejected()
    {
        var customer = _factory.NewClient();
        await customer.LoginAsync("customer1@acme-hospital.test");
        var reviewId = Regex.Match(await customer.GetHtmlAsync("/Portal"), @"/Portal/Review/(\d+)").Groups[1].Value;
        var pageUrl = "/Portal/Review/" + reviewId;

        var response = await customer.PostAsync(pageUrl + "/Comment", pageUrl, ("NewComment.Text", new string('x', 2001)));

        Assert.NotEqual(HttpStatusCode.Redirect, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Fails_AndOpenRedirectIsBlocked()
    {
        var client = _factory.NewClient();

        var wrong = await client.LoginAsync("employee@andtr.test", "wrong-password");
        Assert.NotEqual(HttpStatusCode.Redirect, wrong.StatusCode);

        var ok = await client.PostAsync("/Account/Login", "/Account/Login",
            ("Email", "employee@andtr.test"), ("Password", "Passw0rd!"), ("ReturnUrl", "https://evil.test/"));
        Assert.Equal(HttpStatusCode.Redirect, ok.StatusCode);
        Assert.DoesNotContain("evil.test", AppClient.Location(ok) ?? string.Empty);
    }

    [Fact]
    public async Task Registration_AlwaysCreatesACustomer_NeverAnEmployee()
    {
        var client = _factory.NewClient();
        var email = "newcust-" + Guid.NewGuid().ToString("N")[..8] + "@example.test";

        var register = await client.PostAsync("/Account/Register", "/Account/Register",
            ("DisplayName", "New Customer"), ("Organisation", "Test Org"), ("Email", email),
            ("Password", "Str0ng!Passw0rd"), ("ConfirmPassword", "Str0ng!Passw0rd"), ("Role", "Employee"));
        Assert.Equal(HttpStatusCode.Redirect, register.StatusCode);

        await client.LoginAsync(email, "Str0ng!Passw0rd");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Portal")).StatusCode);
        Assert.True(AppClient.IsRedirectTo(await client.GetAsync("/Reviews"), "/Account/AccessDenied"));
    }
}
