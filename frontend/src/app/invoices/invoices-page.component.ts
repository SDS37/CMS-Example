import { DOCUMENT, formatNumber, registerLocaleData } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import localeSwedish from '@angular/common/locales/sv';
import { afterRenderEffect, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of, startWith, Subject, switchMap } from 'rxjs';
import { InvoicesPage, UserInvoice } from './invoices.models';
import { InvoicesService } from './invoices.service';

registerLocaleData(localeSwedish);

const English = 'en';
const Swedish = 'sv';
const EnglishLocale = 'en-US';
const AmountDigits = '1.2-2';
const EnglishLoadingText = 'Loading invoices…';
const SwedishLoadingText = 'Laddar fakturor…';
const EnglishErrorText = 'Could not load the page. Try again.';
const SwedishErrorText = 'Kunde inte hämta sidan. Försök igen.';
const EnglishRetryLabel = 'Try again';
const SwedishRetryLabel = 'Försök igen';

@Component({
  standalone: true,
  selector: 'app-invoices-page',
  templateUrl: './invoices-page.component.html',
  styleUrl: './invoices-page.component.css',
})
export class InvoicesPageComponent {
  private readonly document = inject(DOCUMENT);
  private readonly invoices = inject(InvoicesService);
  private readonly reloads = new Subject<void>();

  protected readonly view = toSignal(
    this.reloads.pipe(
      startWith(undefined),
      switchMap(() =>
        this.invoices.getPage().pipe(
          map((page) => ({
            status: 'ok' as const,
            page: this.prepare(page),
            errorText: undefined,
            retryLabel: undefined,
            language: page.language,
            statusText: '',
          })),
          catchError((error: unknown) => of(this.errorView(error))),
          startWith(this.loadingView())
        )
      )
    ),
    { initialValue: this.loadingView() }
  );

  protected reloadPage(): void {
    this.reloads.next();
  }

  constructor() {
    afterRenderEffect(() => {
      const view = this.view();
      if (!view.language) {
        return;
      }

      this.document.documentElement.lang = view.language;
      if (view.page) {
        this.document.title = view.page.heading;
      }
    });
  }

  private errorView(error: unknown): {
    status: 'error';
    page: undefined;
    errorText: string;
    retryLabel: string;
    language: string;
    statusText: string;
  } {
    const reported = reportedError(error);
    const language = reported?.language ?? this.browserLanguage();
    const english = language.toLowerCase().startsWith(English);
    const errorText = reported?.errorText ?? (english ? EnglishErrorText : SwedishErrorText);

    return {
      status: 'error',
      page: undefined,
      errorText,
      retryLabel: reported?.retryLabel ?? (english ? EnglishRetryLabel : SwedishRetryLabel),
      language,
      statusText: errorText,
    };
  }

  private loadingView(): {
    status: 'loading';
    page: undefined;
    errorText: undefined;
    retryLabel: undefined;
    language: undefined;
    statusText: string;
  } {
    const english = this.browserLanguage() === English;

    return {
      status: 'loading',
      page: undefined,
      errorText: undefined,
      retryLabel: undefined,
      language: undefined,
      statusText: english ? EnglishLoadingText : SwedishLoadingText,
    };
  }

  private prepare(page: InvoicesPage): PreparedPage {
    return {
      ...page,
      invoices: page.invoices.map((invoice) => ({
        ...invoice,
        amountText: formatNumber(invoice.amount, this.amountLocale(page.language), AmountDigits),
      })),
    };
  }

  private amountLocale(language: string): string {
    if (language === Swedish) {
      return Swedish;
    }

    return EnglishLocale;
  }

  private browserLanguage(): string {
    const language = this.document.defaultView?.navigator.language ?? '';
    if (language.toLowerCase().startsWith(English)) {
      return English;
    }

    return Swedish;
  }
}

interface InvoiceRow extends UserInvoice {
  amountText: string;
}

interface PreparedPage extends Omit<InvoicesPage, 'invoices'> {
  invoices: InvoiceRow[];
}

function reportedError(error: unknown): { errorText: string; language: string; retryLabel?: string } | undefined {
  if (!(error instanceof HttpErrorResponse) || typeof error.error !== 'object' || error.error === null) {
    return undefined;
  }

  const body = error.error as { errorText?: unknown; language?: unknown; retryLabel?: unknown };
  if (typeof body.errorText !== 'string' || typeof body.language !== 'string' || body.language.length === 0) {
    return undefined;
  }

  return {
    errorText: body.errorText,
    language: body.language,
    retryLabel: typeof body.retryLabel === 'string' ? body.retryLabel : undefined,
  };
}
