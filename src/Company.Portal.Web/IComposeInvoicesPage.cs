namespace Company.Portal.Web;

internal interface IComposeInvoicesPage
{
    Task<InvoicesPageResponse?> Get(string oidcSubject, string language, CancellationToken cancellationToken);
}
