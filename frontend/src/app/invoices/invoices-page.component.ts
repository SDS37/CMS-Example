import { CommonModule, DOCUMENT } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { afterRenderEffect, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of, startWith } from 'rxjs';
import { InvoicesService } from './invoices.service';

const English = 'en';
const Swedish = 'sv';
const EnglishErrorText = 'Could not load the page. Try again.';
const SwedishErrorText = 'Kunde inte hämta sidan. Försök igen.';

@Component({
  standalone: true,
  selector: 'app-invoices-page',
  imports: [CommonModule],
  templateUrl: './invoices-page.component.html',
  styleUrl: './invoices-page.component.css',
})
export class InvoicesPageComponent {
  private readonly document = inject(DOCUMENT);
  private readonly invoices = inject(InvoicesService);

  readonly view = toSignal(
    this.invoices.getPage().pipe(
      map((page) => ({
        status: 'ok' as const,
        page,
        errorText: undefined,
        language: page.language,
      })),
      catchError((error: unknown) => of(this.errorView(error))),
      startWith({
        status: 'loading' as const,
        page: undefined,
        errorText: undefined,
        language: undefined,
      })
    ),
    {
      initialValue: {
        status: 'loading' as const,
        page: undefined,
        errorText: undefined,
        language: undefined,
      },
    }
  );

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
    language: string;
  } {
    const reported = reportedError(error);
    if (reported) {
      return { status: 'error', page: undefined, ...reported };
    }

    const language = this.browserLanguage();
    return {
      status: 'error',
      page: undefined,
      errorText: language === English ? EnglishErrorText : SwedishErrorText,
      language,
    };
  }

  private browserLanguage(): string {
    const language = this.document.defaultView?.navigator.language ?? '';
    if (language.toLowerCase().startsWith(English)) {
      return English;
    }

    return Swedish;
  }
}

function reportedError(error: unknown): { errorText: string; language: string } | undefined {
  if (!(error instanceof HttpErrorResponse) || typeof error.error !== 'object' || error.error === null) {
    return undefined;
  }

  const body = error.error as { errorText?: unknown; language?: unknown };
  if (typeof body.errorText !== 'string' || typeof body.language !== 'string' || body.language.length === 0) {
    return undefined;
  }

  return { errorText: body.errorText, language: body.language };
}
