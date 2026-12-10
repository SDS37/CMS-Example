namespace Company.Portal.Web;

internal static class LocalReturnPath
{
    public const string Home = "/";

    internal static readonly string[] Allowed = [Home];

    public static string Normalize(string? returnUrl)
    {
        int index = Array.IndexOf(Allowed, returnUrl);

        if (index < 0)
        {
            return Home;
        }

        return Allowed[index];
    }
}
