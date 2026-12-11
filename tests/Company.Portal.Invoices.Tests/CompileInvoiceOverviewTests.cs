using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Company.Portal.Invoices.Tests;

public sealed class CompileInvoiceOverviewTests
{
    [Fact]
    public async Task Get_ReturnsOnlyInvoicesForSubject()
    {
        InvoicesDbContext database = CreateDatabase();
        var utcNow = new DateTimeOffset(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);
        var clock = new FrozenClock(utcNow);
        DateOnly today = InvoiceCalendar.Today(clock);
        await DemoInvoiceCatalog.Seed(database, clock, CancellationToken.None);
        var compiler = new CompileInvoiceOverview(new SqlInvoiceStore(database), clock);

        IReadOnlyList<InvoiceOverviewItem> items = await compiler.Get(
            "user-1",
            CancellationToken.None);

        Assert.Equal(3, items.Count);
        Assert.Contains(items, item => item.Status == "Open" && item.IsOverdue && item.DueDate < today);
        Assert.Contains(items, item => item.Status == "Open" && !item.IsOverdue && item.DueDate > today);
        Assert.Contains(
            items,
            item => item.Status == "Paid" && !item.IsOverdue && item.DueDate >= today.AddDays(-365));
    }

    [Fact]
    public async Task Get_UsesTheStockholmDateWhenUtcIsStillThePreviousDay()
    {
        InvoicesDbContext database = CreateDatabase();
        var clock = new FrozenClock(new DateTimeOffset(2026, 12, 7, 23, 30, 0, TimeSpan.Zero));
        DateOnly overdueOn = new(2026, 12, 7);
        DateOnly dueToday = new(2026, 12, 8);
        database.Invoices.AddRange(OpenInvoice(overdueOn), OpenInvoice(dueToday));
        await database.SaveChangesAsync(CancellationToken.None);
        var compiler = new CompileInvoiceOverview(new SqlInvoiceStore(database), clock);

        IReadOnlyList<InvoiceOverviewItem> items = await compiler.Get(
            DemoInvoiceCatalog.DefaultSubject,
            CancellationToken.None);

        Assert.Contains(items, item => item.DueDate == overdueOn && item.IsOverdue);
        Assert.Contains(items, item => item.DueDate == dueToday && !item.IsOverdue);
    }

    [Fact]
    public async Task Get_DropsInvoicesDueMoreThan365StockholmDaysAgo()
    {
        InvoicesDbContext database = CreateDatabase();
        var clock = new FrozenClock(new DateTimeOffset(2026, 12, 7, 23, 30, 0, TimeSpan.Zero));
        DateOnly kept = new(2025, 12, 8);
        DateOnly dropped = new(2025, 12, 7);
        database.Invoices.AddRange(OpenInvoice(kept), OpenInvoice(dropped));
        await database.SaveChangesAsync(CancellationToken.None);
        var compiler = new CompileInvoiceOverview(new SqlInvoiceStore(database), clock);

        IReadOnlyList<InvoiceOverviewItem> items = await compiler.Get(
            DemoInvoiceCatalog.DefaultSubject,
            CancellationToken.None);

        Assert.Contains(items, item => item.DueDate == kept);
        Assert.DoesNotContain(items, item => item.DueDate == dropped);
    }

    private static InvoiceRecord OpenInvoice(DateOnly dueDate)
    {
        return new InvoiceRecord
        {
            Id = Guid.NewGuid(),
            Subject = DemoInvoiceCatalog.DefaultSubject,
            Amount = 10m,
            Currency = Money.SwedishKrona,
            DueDate = dueDate,
            Status = (int)InvoiceStatus.Open
        };
    }

    private static InvoicesDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<InvoicesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new InvoicesDbContext(options);
    }

    private sealed class FrozenClock(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
