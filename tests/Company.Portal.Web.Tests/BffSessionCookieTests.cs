using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Company.Portal.Web.Tests;

public sealed class BffSessionCookieTests
{
    [Fact]
    public void Development_UsesBareNameOnTheRequestScheme()
    {
        var options = new CookieAuthenticationOptions();

        BffSessionCookie.Configure(options, development: true);

        Assert.Equal(BffSessionCookie.DevelopmentName, options.Cookie.Name);
        Assert.Equal(CookieSecurePolicy.SameAsRequest, options.Cookie.SecurePolicy);
        Assert.DoesNotContain("__Host-", options.Cookie.Name, StringComparison.Ordinal);
        Assert.DoesNotContain("__Secure-", options.Cookie.Name, StringComparison.Ordinal);
    }

    [Fact]
    public void Production_UsesHostPrefixAndRequiresHttps()
    {
        var options = new CookieAuthenticationOptions();

        BffSessionCookie.Configure(options, development: false);

        Assert.Equal(BffSessionCookie.Name, options.Cookie.Name);
        Assert.Equal(CookieSecurePolicy.Always, options.Cookie.SecurePolicy);
        Assert.Equal("/", options.Cookie.Path);
        Assert.Equal(SameSiteMode.Strict, options.Cookie.SameSite);
        Assert.True(options.Cookie.HttpOnly);
    }
}
