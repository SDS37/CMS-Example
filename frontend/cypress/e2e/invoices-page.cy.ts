describe('Mina fakturor', () => {
  it('shows the invoices from the published test site', () => {
    cy.visit('/bff/login?returnUrl=/');

    cy.contains('h1', 'My invoices');
    cy.document().its('documentElement.lang').should('eq', 'en');
    cy.contains('li', 'Paid').should('not.have.class', 'overdue');
    cy.contains('li.overdue', 'Open');
    cy.contains('li.overdue', 'Overdue');
    cy.contains('SEK');
  });
});
