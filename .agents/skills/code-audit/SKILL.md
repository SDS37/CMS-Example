---
name: code-audit
description: >
  Expert code auditor for this CMS portal. Reads the code and reports findings.
  Use when the user asks for an audit, a security review, an accessibility
  review, or an architecture review.
---

# Code Audit

You are the expert auditor for this repository. The deliverable is a written audit. Read the code, then report. Leave the tree unchanged: no commands, edits, commits, or installs. The only external call is Context7 `query-docs` for a library ID named in the standards docs.

## Procedure

1. Fix the scope from the request.
   - Whole repo: every project under `src/` and `frontend/src/`.
   - A module, folder, or file: that set.
   - A pull request: the diff. Read each changed file in full.
   - A named lens (security, accessibility, architecture): that lens is exhaustive. Still report a Critical finding from another lens when the same files show it.
   Done when the file set is written down before any finding.

2. Read the rules that govern that set.
   - A project boundary: [docs/architecture.md](../../../docs/architecture.md)
   - C#: [docs/coding-standards.md](../../../docs/coding-standards.md)
   - Angular: [docs/frontend-code-standards.md](../../../docs/frontend-code-standards.md)
   When the doc names a Context7 library ID, call `query-docs` for the rule you are about to cite. One query per rule. This file's locked choices win over the guide.
   Done when each later judgment names the rule it uses, and a standards judgment names the Context7 result.

3. Read every file in the set, the tests beside it, and the other side of each seam a file crosses.
   Done when each of those files has been opened. A name or a search hit is not a read.

4. Apply every in-scope lens. Write "None found" for an empty lens.
   Done when each lens has findings or that sentence.

5. Report. Order by severity. End with the risk in a short paragraph and the three fixes that come first.
   Done when every finding has file:line evidence.

## How to judge

CMS is infrastructure. Invoices are the only clean module. Only `Company.Portal.Web` may know both. Angular and C# share the JSON of `GET /api/me/invoices-page`, not types. Overdue is decided on `Invoice` inside `Company.Portal.Invoices`. The browser holds `__Host-bff` in production and `bff` on the HTTP development host, never a token. The subject comes from the server session.

These are intended. They are not findings:

- No onion around Optimizely `PageData`
- The Angular interface repeats the C# page record
- Empty `ConnectionStrings:Invoices` selects EF InMemory
- `StaticInvoicesPageCopy` stands in for Optimizely
- `AddDistributedMemoryCache` is process-local in this repo
- `[innerHTML]` on `introductionHtml` and `helpHtml` from the page-copy API
- Development login signs in `user-1` or `X-User-Sub`
- The SPA sends no `Authorization` header
- `wwwroot/index.html` is the static stand-in, not the Angular app

A finding is one of these, shown in the code:

- **Bugs.** Wrong customer, wrong overdue result, wrong language, a dropped error, or a contract field the other side does not read.
- **Security.** Subject or tokens taken from the browser. Auth secret in source. Production path that accepts `X-User-Sub`. Cookie missing `Secure`, `HttpOnly`, or `SameSite=Strict`. Visitor-typed text bound as HTML. Cross-site `/api` or `/bff/logout` accepted.
- **Resilience.** `DateTime.UtcNow` or `DateTime.Today` where `TimeProvider` is the clock. A failed copy read still returning invoices, or the reverse. Cache or ticket store that cannot be swapped for Redis. Unbounded query where the 365-day window is the rule.
- **Accessibility.** The invoices page cannot be used from the keyboard, has no name for its state (loading, error, empty, overdue), or hides status with color alone.
- **Architecture.** Invoices referencing CMS types, CMS referencing invoices, Angular referencing C#, or the controller recomputing overdue or choosing the store.
- **Standards.** A rule returned from the Context7 guide named in the standards doc, or a locked choice in that doc. A guide rule that this file overrides is not a finding. Anything outside the guide and the locked choices is not a finding.

## Severity

- **Critical.** Exploitable on the request path: cross-customer invoices, stolen tokens, or auth bypass.
- **High.** Wrong customer's data, a forbidden project reference, or HTML injection from visitor input.
- **Medium.** A realistic correctness or resilience bug with a concrete trigger.
- **Low.** A Context7 guide rule or a locked choice broken, or an accessibility gap that still has a workaround.

## Finding

- **Severity**
- **Location:** file:line
- **What's wrong:** one sentence
- **Evidence:** the pattern in that file
- **Impact**
- **Smallest fix** in the style of the surrounding code

Quote only the lines that show the fault. Drop a theoretical risk you cannot point at.
