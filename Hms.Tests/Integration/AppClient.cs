using System.Net;
using System.Text.RegularExpressions;

namespace Hms.Tests.Integration;

public class AppClient
{
    private static readonly Regex TokenPattern =
        new("name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"", RegexOptions.Compiled);

    private readonly HttpClient _http;

    public AppClient(HttpClient http) => _http = http;

    public async Task<HttpResponseMessage> GetAsync(string url) => await _http.GetAsync(url);

    public async Task<string> GetHtmlAsync(string url)
    {
        var response = await _http.GetAsync(url);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> TokenFromAsync(string url)
    {
        var html = await GetHtmlAsync(url);
        var match = TokenPattern.Match(html);
        Assert.True(match.Success, "No anti-forgery token found on " + url);
        return match.Groups[1].Value;
    }

    public async Task<HttpResponseMessage> PostAsync(string url, string tokenPage, params (string Key, string Value)[] fields)
    {
        var token = await TokenFromAsync(tokenPage);
        var form = fields.Select(f => new KeyValuePair<string, string>(f.Key, f.Value))
            .Append(new KeyValuePair<string, string>("__RequestVerificationToken", token));
        return await _http.PostAsync(url, new FormUrlEncodedContent(form));
    }

    public async Task<HttpResponseMessage> PostWithoutTokenAsync(string url, params (string Key, string Value)[] fields) =>
        await _http.PostAsync(url, new FormUrlEncodedContent(fields.Select(f => new KeyValuePair<string, string>(f.Key, f.Value))));

    public async Task<HttpResponseMessage> LoginAsync(string email, string password = "Passw0rd!")
    {
        var response = await PostAsync("/Account/Login", "/Account/Login", ("Email", email), ("Password", password));
        return response;
    }

    public static string? Location(HttpResponseMessage response) => response.Headers.Location?.ToString();

    public static bool IsRedirectTo(HttpResponseMessage response, string pathFragment) =>
        response.StatusCode == HttpStatusCode.Redirect &&
        (Location(response) ?? string.Empty).Contains(pathFragment, StringComparison.OrdinalIgnoreCase);
}
