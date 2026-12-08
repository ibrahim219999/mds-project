# Team contract (frozen at the Phase 0 scaffold)

This is the agreement that lets Member A and Member B work on separate branches with no dependency on each other.
Anything here changes only through `docs/contract-changes.md` (see "Change protocol").

## 1. Branches

| Branch | Owner | Contains |
|---|---|---|
| `main` | both | Phase 0 scaffold, then the merged result in Phase 2 |
| `feature/member-a-research` | Member A | Research Workbench (employee side) |
| `feature/member-b-collaboration` | Member B | Access and Collaboration (identity, sharing, customer side) |

## 2. File ownership (the rule that prevents merge conflicts)

| Path | Owner |
|---|---|
| `Controllers/{Notices,Search,Reviews,SavedSearch}Controller.cs`, `Views/{Notices,Search,Reviews,SavedSearch}/` | **A** |
| `Services/Research/`, `Extensions/ResearchModule.cs`, `Data/Seed/NoticeSeeder.cs` (+ any other A seeder), `Views/Shared/_NavResearch.cshtml` | **A** |
| `Hms.Tests/Research/`, `docs/design/member-a/`, `docs/agile/sprint-log-a.md`, `docs/testing/manual-tests-a.md` | **A** |
| `Controllers/{Account,Users,Share,Portal,Feedback,Report}Controller.cs`, `Views/{Account,Users,Share,Portal,Feedback,Report}/` | **B** |
| `Services/Collab/`, `Extensions/CollabModule.cs`, `Data/Seed/CollabSeeder.cs` (+ any other B seeder), `Views/Shared/_NavCollab.cshtml` | **B** |
| `Hms.Tests/Collab/`, `docs/design/member-b/`, `docs/agile/sprint-log-b.md`, `docs/testing/manual-tests-b.md` | **B** |
| Everything else (models, `AppDbContext`, configurations, migrations, `Program.cs`, `_Layout`, `_ViewImports`, `Auth/`, `Home`, `Dev`, csproj, test helpers, `site.css`) | **Frozen** (shared) |

Each member's `ViewModels` live in a subfolder named after their area, for example `Models/ViewModels/Research/` (A) and `Models/ViewModels/Collab/` (B).
Static assets: A uses `wwwroot/js/research.js` and `wwwroot/css/research.css`; B uses `wwwroot/js/collab.js` and `wwwroot/css/collab.css`. If you need a stylesheet or script on every page, include it from your own partial/view with a `@section Scripts` or a `<link>` inside your own views.

## 3. Entities (Notice mirrors the FDA dataset)

| Entity | Fields | Owner of behaviour |
|---|---|---|
| `Notice` | Id, RecallNumber (unique), ProductCode, ProductCodeName, RegulationNumber, ProductDescription, TradeName, RecallClass (I/II/III), ClassificationDate, PostedDate, TerminationDate?, FeiNumber, FirmName, RecallReason | A |
| `RiskReview` | Id, Title, Description, DeviceUnderReview, Findings, Status (Draft/Shared/Closed), CreatedById, CreatedAt, UpdatedAt | A |
| `ReviewNotice` | ReviewId + NoticeId (composite key), Relevance, EmployeeComment, AddedAt | A |
| `SavedSearch` | Id, OwnerId, Name, QueryJson, CreatedAt | A |
| `ApplicationUser` (Identity) | Id, DisplayName, Organisation (+ Identity fields). Role via Identity roles | B |
| `Share` | Id, ReviewId, CustomerId, SharedById, SharedAt, RevokedAt? | B |
| `Comment` | Id, ReviewId, NoticeId?, AuthorId, AuthorRole, Text, CreatedAt, IsRead | B |
| `AuditLog` | Id, UserId?, Action, ReviewId?, Details, Timestamp | B |

The schema is created by the single baseline migration `Data/Migrations/*_InitialCreate`. **Do not add migrations on a feature branch.**

## 4. Routes

| Route | Owner |
|---|---|
| `/Notices`, `/Notices/Details/{id}`, `/Search`, `/SavedSearch` | A |
| `/Reviews`, `/Reviews/Details/{id}`, `/Reviews/Create` (other `/Reviews/...` actions are A's to add) | A |
| `/Share/Manage/{reviewId}` | B (A's review page only links here) |
| `/Portal`, `/Portal/Review/{id}` | B |
| `/Feedback/Review/{reviewId}` | B (A's review page only links here) |
| `/Report/Review/{reviewId}` | B (A's review page only links here) |
| `/Account/Login`, `/Account/Register`, `/Account/AccessDenied`, `/Users` | B |
| `/Dev/As/{key}` | shared (dev only) |

Each side already has a placeholder controller for every route above (it shows a "not built on this branch yet" page). The owner overwrites it.

## 5. Authentication in Phase 1: DevAuth

`appsettings.json` has `"Auth": { "UseDevAuth": true }`. While it is true, `DevAuthHandler` signs every request in as one of the seeded demo users, chosen from the navbar's "Dev user" dropdown (`/Dev/As/employee`, `/Dev/As/customer1`, `/Dev/As/customer2`). It defaults to the employee.

| Key | Id | Email | Role | Password |
|---|---|---|---|---|
| employee | `emp-0001` | employee@andtr.test | Employee | `Passw0rd!` |
| customer1 | `cust-0001` | customer1@acme-hospital.test | Customer | `Passw0rd!` |
| customer2 | `cust-0002` | customer2@zenmed.test | Customer | `Passw0rd!` |

Both DevAuth and real login produce the same claims: `NameIdentifier` = user Id, `Name` = email, role claim = `Employee` or `Customer`. Use `User.GetUserId()`, `User.IsEmployee()`, `User.IsCustomer()` (in `Auth/UserExtensions.cs`) and the policies `Policies.EmployeeOnly` / `Policies.CustomerOnly`. Never read the dev cookie directly. In Phase 2, `UseDevAuth` is set to `false` and real login takes over with no code change in A's area.

## 6. Seeding

Seeders implement `IDataSeeder` and run in ascending `Order` at startup. Each must be **idempotent** (safe to run on every start).

| Order | Seeder | Owner | Does |
|---|---|---|---|
| 0 | `IdentitySeeder` | shared | roles and the three demo users |
| 10 | `NoticeSeeder` | A | imports `Data/Seed/FDAdataset.xlsx` into `Notices` if the table is empty; may add one demo review |
| 20 | `CollabSeeder` | B | demo shares and comments. If `Notices` is empty (A's seeder is not on this branch), it first inserts a few clearly named demo notices so B can work alone. When both branches are merged it reuses A's imported notices instead |

B's demo notices must use recall numbers that start with `DEMO-` so they can never collide with the real dataset.

## 7. Contract between the two halves

- A's review pages link to `/Share/Manage/{id}`, `/Feedback/Review/{id}`, `/Report/Review/{id}` by plain URL. They do not reference B's classes.
- B reads reviews and notices only through the shared entities and `AppDbContext`. B does not call A's services.
- A never reads `Share`, `Comment` or `AuditLog` for its own features, and never calls B's services.
- A review's `Status` is set to `Shared` by B's sharing code when the first share is created. A treats `Shared` and `Closed` reviews as still editable by the employee.

## 8. Change protocol

1. Schema or shared-file change needed? Write one line in `docs/contract-changes.md` (who, what, why) and tell the other member.
2. Changes must be **additive** (a new nullable column, a new table, a new helper). Do not rename or remove anything.
3. If you need something from the other member's area, build a local stub inside your own folders and note it in `docs/integration-notes.md`. It is resolved in Phase 2.
4. Never edit a file the other member owns.

## 9. Quality rules (from the marking criteria)

Correct indentation, no trailing whitespace, no commented-out code, no unused variables or usings, a short comment above each class and non-obvious method, and input validation plus error handling on every action that takes input. Run `dotnet format` before committing.
