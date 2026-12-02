# Company.Portal

Compilable slice from the design chat: Optimizely-style CMS + Angular contract + .NET BFF + invoices module.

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

Development session: open http://localhost:4200/bff/login. The BFF sets an `__Host-bff` cookie for `user-1` unless that login request sends `X-User-Sub`. Production login is the authorization-code flow (`Auth:Authority`, `Auth:ClientId`, `Auth:ClientSecret`). The browser does not store tokens.

`npm run build:wwwroot` copies a production build into `wwwroot`.

CMS copy is static. Replace `StaticInvoicesPageCopy` with Optimizely in production.

## Build and test

```bash
dotnet test Company.Portal.sln
```

## Docs packed from the chat

| File | Content |
|---|---|
| `docs/origin-requirements.md` | Job kravlista and inferred stack |
| `docs/architecture.md` | Why not full onion; runtime map |
| `docs/coding-standards.md` | Doomen + clean-code-dotnet |
| `docs/angular-build.md` | `ng build` and CI copy into wwwroot |
| `docs/frontend-code-standards.md` | Angular app conventions |
