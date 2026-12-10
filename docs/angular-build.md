# Angular build process

`frontend/` is an Angular 22 workspace (latest stable at the time it was added). Node must be `^22.22.3`, `^24.15.0`, or newer (`frontend/.nvmrc` selects 24). The invoices page, service, models, and auth interceptor live under `frontend/src/app`.

## Local

Run the BFF, then the Angular dev server. `proxy.conf.json` forwards `/api` and `/bff` to `http://localhost:5088`.

```mermaid
flowchart LR
    browser[Browser] --> ng["ng serve :4200"]
    ng -->|"proxy /api and /bff"| bff["dotnet run :5088"]
```

```text
dotnet run --project src/Company.Portal.Web
cd frontend && npm ci && npm start
```

Open the URL `ng serve` prints (default http://localhost:4200).

## Production flow

```mermaid
flowchart TD
    frontend[frontend] --> build["npm run build:wwwroot"]
    build --> dist["dist/portal/browser"]
    dist --> wwwroot["src/Company.Portal.Web/wwwroot"]
    wwwroot --> publish["dotnet publish"]
    publish --> host["ASP.NET serves SPA and /api"]
```

```text
cd frontend
npm ci
npm run build:wwwroot
dotnet publish src/Company.Portal.Web
```

`build:wwwroot` runs `ng build` and copies `dist/portal/browser/` onto `src/Company.Portal.Web/wwwroot/`.

Runtime: ASP.NET serves the SPA from `wwwroot`. API calls stay same-origin (`/api/me/invoices-page`).

## What `ng build` does

1. Read `angular.json` build target (`@angular/build:application` on new apps, esbuild).
2. Compile templates + TypeScript.
3. Bundle, tree-shake, code-split lazy routes.
4. Minify and hash filenames in production.
5. Emit `index.html` plus JS/CSS/assets.

`ng serve` is for local reload only. Do not deploy it.

## CI and CD

`.github/workflows/portal.yml` is the pipeline GitHub runs. `azure-pipelines.yml` is the Azure DevOps host for that same pipeline. Both call `scripts/portal-ci.sh` and `scripts/cypress-site.sh`, so the commands are written once.

```mermaid
flowchart LR
    ci["CI: unit tests and publish"] --> cd["CD environment test"]
    cd --> cypress["Cypress against that site"]
```

CI runs on every push and pull request to `main`: `dotnet test`, `npm test`, `build:wwwroot`, then `dotnet publish`.

CD runs on `main` after CI. It starts that published build in the `test` environment and Cypress opens `/bff/login` on that site, then the invoices page. It does not run against `ng serve`. The test host is Development, so login creates a server session for `user-1` before a real identity provider is configured.
