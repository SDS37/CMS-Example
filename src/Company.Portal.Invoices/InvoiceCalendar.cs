namespace Company.Portal.Invoices;

internal static class InvoiceCalendar
{
    private const string StockholmTimeZoneId = "Europe/Stockholm";
    private static readonly TimeZoneInfo Stockholm = TimeZoneInfo.FindSystemTimeZoneById(StockholmTimeZoneId);

    public static DateOnly Today(TimeProvider clock)
    {
        DateTimeOffset local = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Stockholm);
        return DateOnly.FromDateTime(local.DateTime);
    }
}
