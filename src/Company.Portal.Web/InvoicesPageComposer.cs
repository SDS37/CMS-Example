using Company.Portal.Cms;
using Company.Portal.Invoices;

namespace Company.Portal.Web;

internal sealed class InvoicesPageComposer(
    IProvideInvoicesPageCopy pageCopy,
    ICompileInvoiceOverview invoices) : IComposeInvoicesPage
{
    public async Task<InvoicesPageResponse?> Get(
        string oidcSubject,
        string language,
        CancellationToken cancellationToken)
    {
        Task<InvoicesPageCopy?> copyTask = pageCopy.Get(language, cancellationToken);
        Task<IReadOnlyList<InvoiceOverviewItem>> invoicesTask = invoices.Get(oidcSubject, cancellationToken);

        await Task.WhenAll(copyTask, invoicesTask).ConfigureAwait(false);

        InvoicesPageCopy? copy = await copyTask.ConfigureAwait(false);

        if (copy is null)
        {
            return null;
        }

        IReadOnlyList<InvoiceOverviewItem> labeled = WithStatusLabels(
            await invoicesTask.ConfigureAwait(false),
            copy);

        return new InvoicesPageResponse(
            copy.Heading,
            copy.IntroductionHtml,
            copy.HelpHtml,
            copy.Language,
            copy.LoadingText,
            copy.ErrorText,
            copy.DueLabel,
            copy.OverdueLabel,
            copy.EmptyText,
            labeled);
    }

    private static IReadOnlyList<InvoiceOverviewItem> WithStatusLabels(
        IReadOnlyList<InvoiceOverviewItem> invoices,
        InvoicesPageCopy copy)
    {
        return [.. invoices.Select(invoice => invoice with { Status = LabelFor(invoice.Status, copy) })];
    }

    private static string LabelFor(string status, InvoicesPageCopy copy)
    {
        if (status == InvoiceStatusNames.Open)
        {
            return copy.OpenLabel;
        }

        if (status == InvoiceStatusNames.Paid)
        {
            return copy.PaidLabel;
        }

        if (status == InvoiceStatusNames.WrittenOff)
        {
            return copy.WrittenOffLabel;
        }

        return status;
    }
}
