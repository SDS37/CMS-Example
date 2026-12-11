using Microsoft.AspNetCore.Http;
using Xunit;

namespace Company.Portal.Web.Tests;

public sealed class RejectCrossOriginRequestsTests
{
    [Fact]
    public async Task DifferentPort_IsRejected()
    {
        HttpContext context = await Send("http", new HostString("localhost", 5088), "http://localhost:4200");

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.False(context.Items.ContainsKey("continued"));
    }

    [Fact]
    public async Task SamePort_Continues()
    {
        HttpContext context = await Send("http", new HostString("localhost", 5088), "http://localhost:5088");

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(context.Items.ContainsKey("continued"));
    }

    [Fact]
    public async Task OmittedHttpPort_MatchesOriginOnPort80()
    {
        HttpContext context = await Send("http", new HostString("localhost"), "http://localhost");

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(context.Items.ContainsKey("continued"));
    }

    [Fact]
    public async Task OmittedHttpsPort_MatchesOriginOnPort443()
    {
        HttpContext context = await Send("https", new HostString("localhost"), "https://localhost");

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(context.Items.ContainsKey("continued"));
    }

    [Fact]
    public async Task CrossSiteFetch_IsRejected()
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("portal.example");
        context.Request.Path = "/api/me/invoices-page";
        context.Request.Headers.Origin = "https://portal.example";
        context.Request.Headers["Sec-Fetch-Site"] = "cross-site";

        await Invoke(context);

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
    }

    private static async Task<HttpContext> Send(string scheme, HostString host, string origin)
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = scheme;
        context.Request.Host = host;
        context.Request.Path = "/api/me/invoices-page";
        context.Request.Headers.Origin = origin;
        await Invoke(context);
        return context;
    }

    private static Task Invoke(HttpContext context)
    {
        var middleware = new RejectCrossOriginRequests(httpContext =>
        {
            httpContext.Items["continued"] = true;
            httpContext.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        });

        return middleware.Invoke(context);
    }
}
