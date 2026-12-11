namespace Company.Portal.Cms;

public sealed record InvoicesPageCopy(
    string Heading,
    string IntroductionHtml,
    string HelpHtml,
    string Language,
    string LoadingText,
    string ErrorText,
    string DueLabel,
    string OverdueLabel,
    string EmptyText,
    string OpenLabel,
    string PaidLabel,
    string WrittenOffLabel);
