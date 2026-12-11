namespace Company.Portal.Web;

internal sealed class RejectCrossOriginRequests(RequestDelegate next)
{
    private const int HttpPort = 80;
    private const int HttpsPort = 443;

    public Task Invoke(HttpContext context)
    {
        if (IsSessionBound(context.Request.Path) && IsCrossOrigin(context.Request))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        return next(context);
    }

    private static bool IsSessionBound(PathString path)
    {
        return path.StartsWithSegments("/api") || path.StartsWithSegments("/bff/logout");
    }

    private static bool IsCrossOrigin(HttpRequest request)
    {
        if (string.Equals(request.Headers["Sec-Fetch-Site"], "cross-site", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        string origin = request.Headers.Origin.ToString();

        if (string.IsNullOrEmpty(origin))
        {
            return false;
        }

        if (!Uri.TryCreate(origin, UriKind.Absolute, out Uri? originUri))
        {
            return true;
        }

        return !SameOrigin(originUri, request);
    }

    private static bool SameOrigin(Uri origin, HttpRequest request)
    {
        if (!string.Equals(origin.Scheme, request.Scheme, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.Equals(origin.Host, request.Host.Host, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return origin.Port == PortOf(request);
    }

    private static int PortOf(HttpRequest request)
    {
        if (request.Host.Port is int port)
        {
            return port;
        }

        if (string.Equals(request.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return HttpsPort;
        }

        return HttpPort;
    }
}
