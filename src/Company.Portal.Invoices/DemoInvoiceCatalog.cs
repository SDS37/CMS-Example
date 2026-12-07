using Microsoft.EntityFrameworkCore;

namespace Company.Portal.Invoices;

public static class DemoInvoiceCatalog
{
    public const string DefaultSubject = "user-1";

    private const int OverdueDaysBeforeToday = 1;
    private const int OpenDaysAfterToday = 1;
    private const int PaidDaysBeforeToday = 60;
    private const int DaysFromDueUntilPaid = 1;

    public static async Task Seed(
        InvoicesDbContext database,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        if (await database.Invoices.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        DateOnly today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        DateOnly overdueDue = today.AddDays(-OverdueDaysBeforeToday);
        DateOnly upcomingDue = today.AddDays(OpenDaysAfterToday);
        DateOnly paidDue = today.AddDays(-PaidDaysBeforeToday);
        DateTimeOffset paidAt = new DateTimeOffset(
            paidDue.AddDays(DaysFromDueUntilPaid).ToDateTime(TimeOnly.MinValue),
            TimeSpan.Zero);

        database.Invoices.AddRange(
            new InvoiceRecord
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                Subject = DefaultSubject,
                Amount = 1250.50m,
                Currency = Money.SwedishKrona,
                DueDate = overdueDue,
                Status = (int)InvoiceStatus.Open
            },
            new InvoiceRecord
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"),
                Subject = DefaultSubject,
                Amount = 430.00m,
                Currency = Money.SwedishKrona,
                DueDate = upcomingDue,
                Status = (int)InvoiceStatus.Open
            },
            new InvoiceRecord
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"),
                Subject = DefaultSubject,
                Amount = 890.00m,
                Currency = Money.SwedishKrona,
                DueDate = paidDue,
                Status = (int)InvoiceStatus.Paid,
                PaidAt = paidAt
            });

        await database.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
