# Profile: web-app

Mostly screens over simple data. One server-side project; pages use the data directly. The least structure of all profiles. A section whose only line is a `Shared section:` pointer has its text in that file: read it only when its `Read when` fits the item, and always at bootstrap.

## Layout
```
src/
  <App>.AppHost/                 local orchestration (Aspire), optional
  <App>.Web/                     Blazor (Server or Auto) — the only deployable
    Pages/<Area>/                page + code-behind (`.razor` + `.razor.cs`)
    Components/                  shared UI components
    Features/<Feature>/          only when an operation has rules: a plain class with the rule, used by the page
    Domain/                      entities; rules as methods when there are any
    Data/                        one DbContext, Configurations/, Migrations/
    Api/                         endpoints under `/api/v1/`, only for what an external client needs
    Common/                      Result/Error, clock, AppJson.Options
    Resources/                   App.resx + the locales of UI locales:
tests/
  <App>.Tests/                   unit + integration + bUnit
```
Include: every-solution-root-also-has-2
Include: the-app-version-is-one-2
Include: born-with-a-mobile-app
Include: with-blazor-interactive-server-state
Include: with-blazor-interactive-server-data
Include: with-blazor-interactive-server-a
Include: a-failed-savechanges-keeps-the
Include: with-asp-net-core-identity-a

## Where business rules live
- Screens over simple data: the page code-behind calls `DbContext` through a scoped factory (`IDbContextFactory`). No API hop, no handler, no DTO mapping for its own sake.
- The moment an operation has a rule (uniqueness, state change, calculation, permission beyond the page), it moves to a class in `Features/<Feature>/` or to the entity. Pages never hold rules.
- Validation: data annotations or a validator on the form model for comfort; the rule itself is checked again where it lives.
- No repository, no mediator, no mapping library, no interface with a single implementation.
Include: an-external-client-mobile
- When pages start sharing rules across areas, or an API becomes the main consumer, record an ADR and move to `monolith`. A mobile client alone does not force `monolith`.

## Test strategy and time budget
| Level | What | Budget |
|---|---|---|
| Unit | Entities and feature classes with rules | < 20 s |
| Integration | Feature classes and endpoints on real PostgreSQL | < 90 s |
| UI | bUnit for pages with logic (states, permissions, language) | < 30 s |
| Full suite | Everything, only on ship | < 2 min |

- Pure CRUD pages get one bUnit smoke test per page (renders, saves, shows the localized error). Do not unit-test EF.
- **One PostgreSQL container for the test project** (Testcontainers, assembly-level fixture); reset between tests, never a container per class.
Include: a-test-host-webapplicationfactory
Include: sqlite-question-5-no
- Dispose every host and factory (`await using`). No `Thread.Sleep`. The gate runs tests with a hang timeout (120 s per test), so a hung test fails with its name.
Include: bunit-with-a-component
Include: a-test-that-replaces
Include: long-text-ui-rule
Include: bunit-after-a-click
Include: a-razor-attribute-mistake
Include: endpoints-answer-their-own
Include: xunit-awesomeassertions
- A bug starts with a test that fails. A budget overrun is a retro finding.

## Architecture tests
Gate: slug web-app-architecture-tests; stack dotnet
A few tests inside `<App>.Tests`:
- `Domain` types do not depend on `Pages`, `Components` or ASP.NET.
- Pages and components contain no LINQ over `DbSet` beyond read queries and `Add/Update/Remove + SaveChanges` — a rule in a page is caught in review, so keep code-behind short (a test flags files over 150 lines).
- Vocabulary: identifiers are English; forbidden terms come from `docs/glossary.md`.
- Every rule of absence is paired with a rule of presence: an empty namespace must fail, not pass.
Include: screens-follow-the-ui-2
Include: layout-every-project-sits

## Kit gallery
Shared section: `docs/agile/profile-sections/kit-gallery.md`. Read when: the item builds or changes the UI kit's gallery page (`/gallery`), adds an entry to it or saves it as HTML.

## MudBlazor scales
Shared section: `docs/agile/profile-sections/mudblazor-scales.md`. Read when: `CLAUDE.md` has no `- UI library: adminlte` line and the item builds or changes the UI kit, its gallery or the `spacing`, `elevation`, `motion` or `control` group of the identity.

## Run-time themes
Shared section: `docs/agile/profile-sections/runtime-themes-mudblazor.md`. Read when: `CLAUDE.md` has no `- UI library: adminlte` line and the item builds or changes the run-time theme module (`Theming/`, `/appearance`, `docs/design/themes/`), the import and generation of themes, or adds the module to an existing kit.

## AdminLTE kit
Shared section: `docs/agile/profile-sections/adminlte-kit.md`. Read when: `CLAUDE.md` has `- UI library: adminlte` and the item adds or changes a screen, the layout, the kit, an icon or a table, or the AdminLTE package.

## AdminLTE run-time themes
Shared section: `docs/agile/profile-sections/adminlte-themes.md`. Read when: `CLAUDE.md` has `- UI library: adminlte` and the item builds or changes the run-time theme module (`Theming/`, `/appearance`, `docs/design/themes/`) or its import and generation of themes.

## Local services (fixed ports and passwords)
Shared section: `docs/agile/profile-sections/local-services.md`. Read when: the item adds or changes a container resource of the AppHost, its port, password or data volume, or `## Local services` of `docs/infra.md`.

## Deploy recipe (containers + Aspire, with an AppHost)
Shared section: `docs/agile/profile-sections/deploy-aspire.md`. Read when: the item changes how an environment is deployed with `aspire deploy`, the AppHost's publish mode, or a Deploy command of `docs/infra.md`.

## Deploy recipe (Azure Container Apps + Aspire)
Shared section: `docs/agile/profile-sections/deploy-aca.md`. Read when: the item touches an environment whose recipe in `docs/infra.md` is `aca`, its Azure resources, custom domain or cost.

## Deploy recipe (containers without Aspire)
Shared section: `docs/agile/profile-sections/deploy-compose.md`. Read when: the item touches an environment whose Deploy command is not an `aspire deploy` line, its compose file or images.

## Staging on every merge
Include: staging-on-every-merge

## Hardening
Include: harden-only-the-browser-reads

## Autonomy
- Delegated: `layout-in-kit` — a layout inside the UI kit's patterns
- Delegated: `field-order` — the order of the fields of a form or a list
- Delegated: `ui-text` — error and empty texts in the kit's tone
