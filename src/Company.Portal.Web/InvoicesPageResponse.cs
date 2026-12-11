using Company.Portal.Invoices;

namespace Company.Portal.Web;

internal sealed record InvoicesPageResponse(
    string Heading,
    string IntroductionHtml,
    string HelpHtml,
    string Language,
    string LoadingText,
    string ErrorText,
    string DueLabel,
    string OverdueLabel,
    string EmptyText,
    IReadOnlyList<InvoiceOverviewItem> Invoices);
