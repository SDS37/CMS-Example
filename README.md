# Company.Portal

A signed-in customer opens the invoices page and sees their recent invoices. The Angular app asks the BFF for one JSON page. The BFF joins CMS copy (heading, introduction, help, and the loading, error, due, overdue, and empty-list labels) with that customer's invoices and marks which ones are overdue.

The copy is Swedish (**Mina fakturor**) unless `Accept-Language` starts with `en`, in which case the heading is **My invoices**. On startup the host seeds demo invoices for subject `user-1` when the store is empty. Development login signs that subject in.

| Piece | Role |
|---|---|
| `frontend/` | Angular app. Renders the invoices page and calls the BFF |
| `Company.Portal.Web` | BFF. Cookie session, `GET /api/me/invoices-page`, and the built UI from `wwwroot` |
| `Company.Portal.Cms` | Page copy. `StaticInvoicesPageCopy` today; replace that loader with Optimizely in production |
| `Company.Portal.Invoices` | Invoice store and overview. Overdue is decided here |

Production login is the authorization-code flow (`Auth:Authority`, `Auth:ClientId`, `Auth:ClientSecret`). The BFF keeps the tokens in the server session. The browser stores the session cookie.

## Prerequisites

- .NET SDK 10 (projects target `net10.0`)
- Node.js `^22.22.3`, `^24.15.0`, or newer. `frontend/.nvmrc` selects 24
- npm, which ships with Node. `npm start` uses the Angular CLI installed in `frontend/`

Invoices use EF Core InMemory until `ConnectionStrings:Invoices` is set to a SQL Server connection string.

## Install

### .NET 10 SDK (macOS)

```bash
brew install dotnet
dotnet --version
```

The reported version must be 10.x. Installers for other systems: https://dotnet.microsoft.com/download/dotnet/10.0

### Node.js

With [nvm](https://github.com/nvm-sh/nvm), from `frontend/`:

```bash
cd frontend
nvm install
nvm use
node --version
```

### Restore dependencies

From the repo root:

```bash
dotnet restore Company.Portal.sln
```

`dotnet restore` downloads the NuGet packages into the local NuGet cache. `dotnet run` and `dotnet test` restore as well.

Frontend packages:

```bash
cd frontend
npm ci
```

## Run

Terminal 1, from the repo root:

```bash
dotnet run --project src/Company.Portal.Web
```

Open http://localhost:5088 for the static page in `wwwroot`.

Terminal 2:

```bash
cd frontend
npm start
```

Open the URL `ng serve` prints (default http://localhost:4200). That dev server proxies `/api` and `/bff` to port 5088.

Sign in at http://localhost:4200/bff/login. The BFF sets a `bff` cookie for `user-1` unless that login request sends `X-User-Sub`. Production keeps the host-prefixed name `__Host-bff`.

`npm run build:wwwroot` copies a production build into `wwwroot`. After that, http://localhost:5088 serves the Angular app and the API from the same host.

## Build and test

```bash
dotnet test Company.Portal.sln
```

## Documentation

| File | Content |
|---|---|
| `docs/architecture.md` | How the Angular app, BFF, CMS, and invoices module run together |
| `docs/angular-build.md` | Local `ng serve` and the production copy into `wwwroot` |
| `docs/coding-standards.md` | C# conventions for this repo |
| `docs/frontend-code-standards.md` | Angular conventions for this repo |
| `docs/origin-requirements.md` | Capabilities the stack was chosen to cover |
