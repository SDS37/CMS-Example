using Microsoft.EntityFrameworkCore;

namespace Company.Portal.Invoices;

internal sealed class SqlInvoiceStore(InvoicesDbContext database) : IRetrieveInvoices
{
    private const int RetentionDays = 365;

    public async Task<IReadOnlyList<Invoice>> ListRecent(
        CustomerSubject subject,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        DateOnly cutoff = today.AddDays(-RetentionDays);

        List<InvoiceRecord> rows = await database.Invoices
            .AsNoTracking()
            .Where(record => record.Subject == subject.Value && record.DueDate >= cutoff)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return [.. rows.Select(ToInvoice)];
    }

    private static Invoice ToInvoice(InvoiceRecord record)
    {
        var snapshot = new InvoiceSnapshot(
            new InvoiceId(record.Id),
            new CustomerSubject(record.Subject),
            new Money(record.Amount, record.Currency),
            record.DueDate,
            (InvoiceStatus)record.Status,
            record.PaidAt);

        return new Invoice(snapshot);
    }
}
