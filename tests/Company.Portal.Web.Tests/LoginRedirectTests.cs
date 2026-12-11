using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Company.Portal.Web.Tests;

public sealed class LoginRedirectTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData(null)]
    [InlineData("/")]
    [InlineData("//evil.example")]
    [InlineData("https://evil.example")]
    [InlineData("/?next=https://evil.example")]
    public async Task Login_RedirectsToTheHomePage(string? returnUrl)
    {
        using HttpClient client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        string address = returnUrl is null
            ? "/bff/login"
            : "/bff/login?returnUrl=" + Uri.EscapeDataString(returnUrl);

        using HttpResponseMessage response = await client.GetAsync(address);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(LocalReturnPath.Home, response.Headers.GetValues("Location").Single());
    }

    [Fact]
    public async Task DevelopmentLogin_UsesTheSubjectHeader()
    {
        using HttpClient client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using HttpRequestMessage login = new(HttpMethod.Get, "/bff/login");
        login.Headers.TryAddWithoutValidation(BffSessionController.UserHeader, "other-user");

        using HttpResponseMessage loginResponse = await client.SendAsync(login);
        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);

        using HttpResponseMessage page = await client.GetAsync("/api/me/invoices-page");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);

        using JsonDocument body = JsonDocument.Parse(await page.Content.ReadAsStringAsync());
        Assert.Equal(0, body.RootElement.GetProperty("invoices").GetArrayLength());
    }

    [Fact]
    public async Task ProductionLogin_ChallengesWithTheHomePage()
    {
        BffSessionController controller = new(new ProductionHost())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        IActionResult result = await controller.Login(subject: null);

        ChallengeResult challenge = Assert.IsType<ChallengeResult>(result);
        Assert.Equal(LocalReturnPath.Home, challenge.Properties?.RedirectUri);
    }

    [Theory]
    [InlineData("sv", "Öppen", "Betald")]
    [InlineData("en-US", "Open", "Paid")]
    public async Task Page_UsesStatusLabelsForTheLanguage(
        string acceptLanguage,
        string openLabel,
        string paidLabel)
    {
        using HttpClient client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using HttpResponseMessage login = await client.GetAsync("/bff/login");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        using HttpRequestMessage request = new(HttpMethod.Get, "/api/me/invoices-page");
        request.Headers.AcceptLanguage.ParseAdd(acceptLanguage);

        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using JsonDocument body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        List<string> statuses = [];
        foreach (JsonElement invoice in body.RootElement.GetProperty("invoices").EnumerateArray())
        {
            statuses.Add(invoice.GetProperty("status").GetString() ?? string.Empty);
        }

        Assert.Contains(openLabel, statuses);
        Assert.Contains(paidLabel, statuses);
    }

    private sealed class ProductionHost : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;

        public string ApplicationName { get; set; } = "Company.Portal.Web";

        public string ContentRootPath { get; set; } = ".";

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
