namespace Company.Portal.Invoices;

internal interface IRetrieveInvoices
{
    Task<IReadOnlyList<Invoice>> ListRecent(
        CustomerSubject subject,
        DateOnly today,
        CancellationToken cancellationToken);
}
