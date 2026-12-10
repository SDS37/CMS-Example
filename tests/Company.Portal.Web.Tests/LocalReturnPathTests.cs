using Xunit;

namespace Company.Portal.Web.Tests;

public sealed class LocalReturnPathTests
{
    [Fact]
    public void Normalize_AcceptsTheHomePage()
    {
        Assert.Equal(LocalReturnPath.Home, LocalReturnPath.Normalize("/"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("//evil.example")]
    [InlineData("https://evil.example")]
    [InlineData("/\\evil.example")]
    [InlineData("/invoices")]
    [InlineData("/?next=https://evil.example")]
    public void Normalize_RejectsUnlistedReturnUrls(string? returnUrl)
    {
        Assert.Equal(LocalReturnPath.Home, LocalReturnPath.Normalize(returnUrl));
    }
}
