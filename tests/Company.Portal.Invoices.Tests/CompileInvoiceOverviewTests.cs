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
        DateOnly today = DateOnly.FromDateTime(utcNow.UtcDateTime);
        await DemoInvoiceCatalog.Seed(database, clock, CancellationToken.None);
        var compiler = new CompileInvoiceOverview(new SqlInvoiceStore(database, clock));

        IReadOnlyList<InvoiceOverviewItem> items = await compiler.Get(
            "user-1",
            today,
            CancellationToken.None);

        Assert.Equal(3, items.Count);
        Assert.Contains(items, item => item.Status == "Open" && item.IsOverdue && item.DueDate < today);
        Assert.Contains(items, item => item.Status == "Open" && !item.IsOverdue && item.DueDate > today);
        Assert.Contains(
            items,
            item => item.Status == "Paid" && !item.IsOverdue && item.DueDate >= today.AddDays(-365));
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
