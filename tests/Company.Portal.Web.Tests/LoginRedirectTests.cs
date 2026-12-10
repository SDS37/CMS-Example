using System.Net;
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
    public async Task ProductionLogin_ChallengesWithTheHomePage()
    {
        BffSessionController controller = new(new ProductionHost())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        IActionResult result = await controller.Login();

        ChallengeResult challenge = Assert.IsType<ChallengeResult>(result);
        Assert.Equal(LocalReturnPath.Home, challenge.Properties?.RedirectUri);
    }

    private sealed class ProductionHost : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;

        public string ApplicationName { get; set; } = "Company.Portal.Web";

        public string ContentRootPath { get; set; } = ".";

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
