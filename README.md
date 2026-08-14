# simple_cms — a CMS feature built as an ABP plug-in

## a. Description of the solution

A simple CMS built on the ABP Framework (10.5, .NET 10) with an Angular front end and SQLite.

The CMS is **not** part of the host application. It lives in its own layered module under
[`modules/simple_cms.Cms`](modules/simple_cms.Cms) and is loaded at runtime through ABP's
plug-in infrastructure. The host has no compile-time reference to it: delete the `plugins/`
folder and the application still starts, just without a CMS.

### What it does

Editors manage **pages** — content entries with a title, a URL slug and a body that is either
rich text (HTML) or Markdown. Each page appears automatically in the site navigation, can
embed uploaded images, and any one page can be promoted to be the site's home page.

- **Authoring** — WYSIWYG editor (Quill) with image upload, or a Markdown mode
- **Delivery** — published pages are readable anonymously, served from a distributed cache
- **Governance** — separate Create / Edit / Delete permissions, soft delete, full auditing
- **Isolation** — multi-tenant: each tenant sees only its own pages, including cached copies

### Structure

```
src/                              the host application (unchanged ABP template)
modules/simple_cms.Cms/src/
  ├─ Domain.Shared                consts, error codes, localization
  ├─ Domain                       Page entity, PageManager, data seeder
  ├─ Application.Contracts        DTOs, IPageAppService, permissions
  ├─ Application                  PageAppService, Mapperly mappers
  ├─ EntityFrameworkCore          CmsDbContext + its own migrations
  └─ HttpApi                      routing, image controller, plug-in composition root
modules/simple_cms.Cms/test/      17 integration tests
angular/src/app/cms/              admin screen, editor, public page renderer
plugins/                          build output the host scans at startup (gitignored)
```

### API

Generated from `PageAppService` by ABP's conventional controllers — there are no controller
classes for pages.

| Method | Route | Access |
|---|---|---|
| GET | `/api/cms/page` | `Cms.Pages` — paged, filterable, sortable |
| GET | `/api/cms/page/{id}` | `Cms.Pages` |
| POST | `/api/cms/page` | `Cms.Pages.Create` |
| PUT | `/api/cms/page/{id}` | `Cms.Pages.Edit` |
| POST | `/api/cms/page/{id}/set-as-home-page` | `Cms.Pages.Edit` |
| DELETE | `/api/cms/page/{id}` | `Cms.Pages.Delete` |
| GET | `/api/cms/page/by-slug?slug=` | anonymous, cached |
| GET | `/api/cms/page/home-page` | anonymous, cached |
| GET | `/api/cms/page/navigation` | anonymous, cached |
| POST | `/api/cms/image` | `Cms.Pages.Create` |
| GET | `/api/cms/image/{name}` | anonymous |

### Running it

Prerequisites: .NET 10 SDK, Node 18/20, `dotnet-ef`, ABP CLI.

First time only:

```bash
dotnet build
abp install-libs
cd src/simple_cms.HttpApi.Host
dotnet dev-certs https -v -ep openiddict.pfx -p 434bfc43-3d86-4727-a898-ba7896d58703
dotnet dev-certs https --trust
cd ../simple_cms.DbMigrator && dotnet run     # creates + seeds the database
cd ../../angular && npm install
```

Then, in two terminals:

```bash
cd src/simple_cms.HttpApi.Host && dotnet run   # https://localhost:44320
cd angular && npm start                        # http://localhost:4200
```

Sign in as `admin` / `1q2w3E*`. Run the tests with:

```bash
dotnet test modules/simple_cms.Cms/test/simple_cms.Cms.Tests/simple_cms.Cms.Tests.csproj
```

---

## b. Technical decisions and tradeoffs

**The CMS is a real plug-in.** The host loads it from the `plugins/` folder at startup and has
no reference to it in code. To keep `dotnet run` a single command, the host project references
the module with `ReferenceOutputAssembly="false"` — that only sets the build order.
*Cost:* the plug-in can only use libraries the host already has. This broke the DbMigrator
twice before it worked.

**The module owns its tables, the host owns the infrastructure.** `CmsDbContext` has its own
migrations but shares the host's connection string. It never says `UseSqlite()`, and the code
never names Redis or a storage provider — it uses `IDistributedCache<T>` and
`IBlobContainer<T>`. So the host can swap the database, the cache or the file storage without
touching the module.

**The plug-in runs its own migrations at startup**, because DbMigrator cannot reference it.
*Cost:* fine for one server, wrong for several. See Next Steps.

**Business rules live in the domain layer.** `Page` has internal setters. `PageManager` holds
the rules that need to look at other rows: slugs must be unique, and only one page can be the
home page. The database enforces the same with a unique index on `(TenantId, Slug)`.
`PageAppService` is written by hand instead of using ABP's `CrudAppService`, which would map
straight onto the entity and skip those rules.

**Small API choices**

- The list DTO leaves out `Content`, so listing pages does not send a megabyte of HTML per row.
- Anonymous readers get a separate DTO with no audit fields.
- A duplicate slug returns **409 Conflict**. ABP returns 403 for every business exception by
  default, which is wrong for a name clash.

**Choices the environment forced**

- **Mapperly, not AutoMapper** — the ABP 10.5 template already uses Mapperly.
- **Quill and marked directly, no Angular wrappers** — wrapper packages do not support this
  Angular version yet.
- **`ToLower()` in the search filter** — SQLite's `instr()` is case-sensitive, so "About" would
  not have matched "about-us".
- **The generated image proxy was deleted** — `abp generate-proxy` produces broken code for file
  uploads. Uploads use `HttpClient` instead.

**Security.** Page content is HTML written by users, so it goes through DOMPurify before it is
shown. Image uploads accept only JPG, PNG, GIF and WebP — SVG is blocked because it can contain
scripts. Uploaded files are renamed with a new GUID.

**What is not ideal**

- SQLite is easy to run but is not a production database.
- The cache is in-memory by default, so it is per-server.
- Two pages with the same title would clash in the menu, because ABP uses the title as the ID.
- Public pages render inside the admin layout.
- The Angular screens have no automated tests.

---

## c. Tools used

- **Claude Code (Opus)** — used throughout for implementation, debugging and review. Every
  behavioural claim in this README was checked against a running application or a passing
  test rather than accepted on assertion.
- **ABP CLI 3.0.8** — `abp install-libs`, `abp generate-proxy` for the typed Angular client.
- **.NET 10 SDK / `dotnet-ef`** — build, test, migrations.
- **Angular CLI 21** — build and dev server.
- **VS Code** with the C# extension.
- **SQLite CLI** — verifying schema, soft deletes and seeded data directly.

---

## d. Next Steps

### i. What I would improve, refactor, or add

1. **A public layout.** Right now a visitor reading a page sees the admin sidebar. Giving `/`
   and `/p/:slug` a simple public shell is the biggest visible improvement left.
2. **Move migrations out of startup.** Running them when the app starts is a race if there is
   more than one server. It should be a separate step.
3. **Page history.** ABP already has the tables for it. Turning on entity change tracking for
   `Page` would give a change log, and "restore this version" on top of that.
4. **Show the code comments in Swagger.** The XML comments are written but not published,
   because XML documentation is turned off in the build.
5. **UI tests.** Playwright over the nine UI features would cover the part the current tests
   cannot reach.
6. **Clear the cache through events** instead of direct calls, so one server's edit clears
   every server's cache.
7. **Small things:** old images are never deleted when content changes, and the UI text is
   hard-coded English even though the module has a translation file.

### ii. Scalability, caching, modularity, architecture

**Weak points today.** There are two: the SQLite file and the single server. SQLite allows one
writer at a time and cannot be shared between machines, so the first step is PostgreSQL or SQL
Server — a one-line change in the host, since the module does not choose the database. The
server itself keeps nothing but its cache, so it can be scaled out once the cache moves.

**Caching.** Pages are read often and changed rarely, and always looked up by slug, so they are
a good fit for a cache. Each page is cached under its slug, and ABP adds the tenant ID to the
key so tenants cannot see each other's content. The default cache is in-memory, which means one
copy per server: with two servers, an edit on one leaves the other showing old content until it
restarts. This is not theoretical — it happened during development when the database was seeded
by a separate process and the running server kept serving a menu that no longer existed.

**Redis** is the right choice here. ABP supports it directly, it is already wired up behind the
`Redis:IsEnabled` setting, and the data is small keyed values with manual clearing, which is
what Redis does well. It also gives shared locks and shared login keys, which several servers
need. Images should move to blob storage behind a CDN instead of being served from the database.

**Modularity.** The plug-in boundary is real and the build enforces it — the host cannot use CMS
types even by accident. The next step is to publish the module as NuGet packages, so the plugins
folder becomes something you deploy rather than something you build.

**Would NoSQL help?** A page is a self-contained document, looked up by slug and read whole,
which is exactly what a document database is good at. **MongoDB** would be the choice, and ABP
supports it. The trade-off is losing what SQL gives for free: the unique index on
`(TenantId, Slug)` would have to be enforced in code. Honestly, the database is not the
bottleneck here — the cache is doing the work — so I would stay on PostgreSQL and only move to
MongoDB if pages grew into large, deeply nested documents.
