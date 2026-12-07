import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { InvoicesPage } from './invoices.models';
import { InvoicesPageComponent } from './invoices-page.component';
import { InvoicesService } from './invoices.service';

describe('InvoicesPageComponent', () => {
  const page: InvoicesPage = {
    heading: 'My invoices',
    introductionHtml: '<p>Open and recently paid invoices.</p>',
    helpHtml: '<p>Contact billing if an amount looks wrong.</p>',
    invoices: [
      {
        id: 'paid',
        amount: 890,
        currency: 'SEK',
        dueDate: '2026-10-08',
        status: 'Paid',
        isOverdue: false,
      },
      {
        id: 'open',
        amount: 1250.5,
        currency: 'SEK',
        dueDate: '2026-12-06',
        status: 'Open',
        isOverdue: true,
      },
    ],
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvoicesPageComponent],
      providers: [
        {
          provide: InvoicesService,
          useValue: { getPage: () => of(page) },
        },
      ],
    }).compileComponents();
  });

  it('shows each invoice status next to the overdue label', async () => {
    const fixture = TestBed.createComponent(InvoicesPageComponent);
    await fixture.whenStable();
    const rows = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('li'));
    const paid = rows.find((row) => row.textContent?.includes('Paid'));
    const open = rows.find((row) => row.textContent?.includes('Open'));

    expect(paid?.textContent).toContain('Paid');
    expect(paid?.classList.contains('overdue')).toBe(false);
    expect(open?.textContent).toContain('Open');
    expect(open?.textContent).toContain('Overdue');
    expect(open?.classList.contains('overdue')).toBe(true);
  });
});
