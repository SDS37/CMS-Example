import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { of, Subject, throwError } from 'rxjs';
import { InvoicesPage } from './invoices.models';
import { InvoicesPageComponent } from './invoices-page.component';
import { InvoicesService } from './invoices.service';

describe('InvoicesPageComponent', () => {
  afterEach(() => {
    document.documentElement.lang = '';
  });

  it('shows the English page copy and sets the document language', async () => {
    const root = await render(page('en'));
    const rows = Array.from(root.querySelectorAll('li'));
    const paid = rows.find((row) => row.textContent?.includes('Paid'));
    const open = rows.find((row) => row.textContent?.includes('Open'));

    expect(document.documentElement.lang).toBe('en');
    expect(document.title).toBe('My invoices');
    expect(paid?.textContent).toContain('890.00');
    expect(paid?.textContent).toContain('due');
    expect(paid?.textContent).toContain('Paid');
    expect(open?.textContent).toContain('1,250.50');
    expect(paid?.classList.contains('overdue')).toBe(false);
    expect(open?.textContent).toContain('Open');
    expect(open?.textContent).toContain('Overdue');
    expect(open?.classList.contains('overdue')).toBe(true);
  });

  it('shows the Swedish page copy and sets the document language', async () => {
    const root = await render(page('sv'));
    const open = Array.from(root.querySelectorAll('li')).find((row) => row.classList.contains('overdue'));

    expect(document.documentElement.lang).toBe('sv');
    expect(document.title).toBe('Mina fakturor');
    expect(open?.textContent?.replaceAll('\u00a0', ' ')).toContain('1 250,50');
    expect(open?.textContent).toContain('Öppen');
    expect(open?.textContent).not.toContain('1,250.50');
    expect(open?.textContent).toContain('förfaller');
    expect(open?.textContent).toContain('Förfallen');
    expect(root.textContent).not.toContain('Overdue');
  });

  it('shows amount, due date, status, and overdue on an overdue row', async () => {
    const root = await render(page('en'));
    const overdue = Array.from(root.querySelectorAll('li')).find((row) => row.classList.contains('overdue'));
    const text = overdue?.textContent ?? '';

    expect(text).toContain('1,250.50');
    expect(text).toContain('2026-12-06');
    expect(text).toContain('Open');
    expect(text).toContain('Overdue');
  });

  it('shows an error sentence when the page cannot be fetched', async () => {
    const root = await withBrowserLanguage('sv-SE', () => renderFailure(() => new Error('offline')));

    expect(root.querySelector('p[role="status"]')?.textContent).toContain('Kunde inte hämta sidan. Försök igen.');
    expect(root.querySelector('button')?.textContent).toContain('Försök igen');
    expect(document.documentElement.lang).toBe('sv');
  });

  it('shows the error sentence from the response when the server sends one', async () => {
    const root = await withBrowserLanguage('en-US', () =>
      renderFailure(
        () =>
          new HttpErrorResponse({
            status: 500,
            error: { errorText: 'From the server', language: 'sv' },
          })
      )
    );

    expect(root.querySelector('[role="status"]')?.textContent).toContain('From the server');
    expect(root.querySelector('button')?.textContent).toContain('Försök igen');
    expect(document.documentElement.lang).toBe('sv');
  });

  it('uses the browser language when the error body has no sentence', async () => {
    const root = await withBrowserLanguage('en-US', () =>
      renderFailure(() => new HttpErrorResponse({ status: 500, error: {} }))
    );

    expect(root.querySelector('p[role="status"]')?.textContent).toContain('Could not load the page. Try again.');
    expect(root.querySelector('button')?.textContent).toContain('Try again');
    expect(document.documentElement.lang).toBe('en');
  });

  it('keeps the same status region when loading becomes an error', async () => {
    const request = new Subject<InvoicesPage>();
    TestBed.resetTestingModule();
    await TestBed.configureTestingModule({
      imports: [InvoicesPageComponent],
      providers: [{ provide: InvoicesService, useValue: { getPage: () => request.asObservable() } }],
    }).compileComponents();

    const fixture = TestBed.createComponent(InvoicesPageComponent);
    await fixture.whenStable();
    const status = (fixture.nativeElement as HTMLElement).querySelector('[role="status"]');
    expect(status?.getAttribute('aria-busy')).toBe('true');
    expect(status?.textContent).toMatch(/Loading invoices|Laddar fakturor/);

    request.error(new Error('offline'));
    fixture.detectChanges();
    await fixture.whenStable();

    expect((fixture.nativeElement as HTMLElement).querySelector('[role="status"]')).toBe(status);
    expect(status?.textContent).toMatch(/Could not load the page|Kunde inte hämta sidan/);
    expect(status?.getAttribute('aria-busy')).toBeNull();
  });

  it('names an empty invoice list', async () => {
    const empty = page('sv');
    empty.invoices = [];
    const root = await render(empty);

    expect(root.querySelector('ul')).toBeNull();
    expect(root.textContent).toContain('Inga fakturor att visa.');
  });

  it('loads the page again when retry is pressed', async () => {
    let calls = 0;
    TestBed.resetTestingModule();
    await TestBed.configureTestingModule({
      imports: [InvoicesPageComponent],
      providers: [
        {
          provide: InvoicesService,
          useValue: {
            getPage: () => {
              calls += 1;
              return calls === 1 ? throwError(() => new Error('offline')) : of(page('en'));
            },
          },
        },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(InvoicesPageComponent);
    await fixture.whenStable();
    const button = (fixture.nativeElement as HTMLElement).querySelector('button');
    expect(button?.getAttribute('type')).toBe('button');
    button?.click();
    fixture.detectChanges();
    await fixture.whenStable();

    expect(calls).toBe(2);
    expect((fixture.nativeElement as HTMLElement).querySelector('h1')?.textContent).toContain('My invoices');
  });
});

function page(language: 'en' | 'sv'): InvoicesPage {
  const english = language === 'en';

  return {
    heading: english ? 'My invoices' : 'Mina fakturor',
    introductionHtml: english
      ? '<p>Open and recently paid invoices.</p>'
      : '<p>Öppna och nyligen betalda fakturor.</p>',
    helpHtml: english
      ? '<p>Contact billing if an amount looks wrong.</p>'
      : '<p>Kontakta ekonomi om ett belopp ser fel ut.</p>',
    language,
    loadingText: english ? 'Loading invoices…' : 'Laddar fakturor…',
    errorText: english ? 'Could not load the page. Try again.' : 'Kunde inte hämta sidan. Försök igen.',
    dueLabel: english ? 'due' : 'förfaller',
    overdueLabel: english ? 'Overdue' : 'Förfallen',
    emptyText: english ? 'No invoices to show.' : 'Inga fakturor att visa.',
    invoices: [
      {
        id: 'paid',
        amount: 890,
        currency: 'SEK',
        dueDate: '2026-10-08',
        status: english ? 'Paid' : 'Betald',
        isOverdue: false,
      },
      {
        id: 'open',
        amount: 1250.5,
        currency: 'SEK',
        dueDate: '2026-12-06',
        status: english ? 'Open' : 'Öppen',
        isOverdue: true,
      },
    ],
  };
}

async function render(page: InvoicesPage): Promise<HTMLElement> {
  TestBed.resetTestingModule();
  await TestBed.configureTestingModule({
    imports: [InvoicesPageComponent],
    providers: [
      {
        provide: InvoicesService,
        useValue: { getPage: () => of(page) },
      },
    ],
  }).compileComponents();

  const fixture = TestBed.createComponent(InvoicesPageComponent);
  await fixture.whenStable();
  return fixture.nativeElement as HTMLElement;
}

async function withBrowserLanguage(language: string, run: () => Promise<HTMLElement>): Promise<HTMLElement> {
  const descriptor = Object.getOwnPropertyDescriptor(Navigator.prototype, 'language');
  Object.defineProperty(Navigator.prototype, 'language', {
    configurable: true,
    get: () => language,
  });

  try {
    return await run();
  } finally {
    if (descriptor) {
      Object.defineProperty(Navigator.prototype, 'language', descriptor);
    }
  }
}

async function renderFailure(fail: () => unknown): Promise<HTMLElement> {
  TestBed.resetTestingModule();
  await TestBed.configureTestingModule({
    imports: [InvoicesPageComponent],
    providers: [{ provide: InvoicesService, useValue: { getPage: () => throwError(fail) } }],
  }).compileComponents();

  const fixture = TestBed.createComponent(InvoicesPageComponent);
  await fixture.whenStable();
  return fixture.nativeElement as HTMLElement;
}
