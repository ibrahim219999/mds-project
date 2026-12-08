# Project Plan: Medical Device Safety & Recall Notice Platform

**Module:** MOD003263, Element 010-1 (70% of element mark). **Team:** 2 members (Member A, Member B). **Stack:** C# / ASP.NET Core MVC (.NET 10).
**Deadline:** Wed 16 Dec 2026, 14:00 (Canvas). **Target submission:** Tue 15 Dec, 18:00. **Feedback release:** 22 Jan 2027.

Sources: `ref/LiveBrief.pdf` (case study) and the Canvas assessment page in `ref/` (task, submission rules, rubric).

---

## 1. What we are building

A web platform for the company **ANDtr** that helps employees with medical-device **risk analysis and review**.

| Actor | Can do |
|---|---|
| **Employee** | Search the provided dataset of safety and recall notices, review results, select relevant notices into a risk review, comment on them, store findings, and share findings with customers |
| **Customer** | Open only the findings shared with them, read the notices and the employee's comments, and add their own comments |
| *Nice to have* | Smarter search, and a generated report of a risk review's findings |

The brief says to consider whether the two roles need different permissions. They do: customers are read-only except for commenting, and see only what is shared with them.

## 2. What is assessed

Each member submits **two files**: an individual report (Word or PDF, **max 15 pages**, Canvas template) and a **ZIP of the full application**. The ZIP is the same for both members. The report is marked individually.

| Rubric criterion | Marks | What it asks for |
|---|---|---|
| Case study & requirements | 10 | 3–4 clear user stories each, prioritised, with your own contribution |
| Wireframes | 7 | 4–6 wireframes linked to user stories, with design rationale |
| Database design (ERD) | 6 | Entities, keys, relationships, and which parts you designed |
| MVC class structure | 7 | Views, controllers and models, with responsibilities and interactions |
| Software implementation | 20 | Your share of the code, code quality, **GitHub evidence of your commits** |
| Testing | 15 | Many documented tests (normal, boundary, error, with expected/actual/pass-fail), failures explained, **personally written unit tests** |
| Plan of software maintenance | 5 | A proposed maintenance plan |
| My individual contribution | 10 | A precise account of what you did, with evidence |
| Progress reviews (weeks 4 and 8) | 5 + 5 | Shown to the tutor |

**Consequence for the plan:** every criterion is judged per person. So the work is split into **vertical slices**. Each member owns requirements, wireframes, tables, controllers, tests and commits for their own slice. A "frontend/backend" split would leave one member with weak evidence in most criteria.

## 3. Flags to confirm

1. **Team size.** Canvas says "a team of 5". We are 2, so scope is trimmed in §6 (only Must/Should items are committed). Tell the tutor, because the marking assumes 5 contributors.
2. **Time.** The due date is 16 Dec and the plan starts 3 Dec, which leaves **13 days**. The "weeks 4 and 8" progress reviews have probably already happened. Ask your tutor whether they were recorded.
3. **Dataset.** The brief says "a provided dataset", but it is **not in `ref/`**. Get it from Canvas or the tutor on day 1. Until then, Member A generates realistic sample data (§7, A1). The importer is built behind an interface so a different format is a small change.
4. **Report template** and the case-study link are on Canvas and not in `ref/`. Download the template now.

## 4. Technology and environment

| Concern | Choice | Why |
|---|---|---|
| Framework | ASP.NET Core MVC, **.NET 10 (LTS)** | Brief requires a web app, rubric requires MVC, assignment requires C#. .NET 8 support ended Nov 2026. |
| Database | **SQLite** via EF Core 10 | One file, no server to install, and the ZIP runs on a marker's machine. |
| Auth | ASP.NET Core Identity with roles `Employee`, `Customer` | Standard and testable. |
| UI | Bootstrap 5 + Razor views | Ships with the MVC template. |
| Import | CsvHelper (plus `System.Text.Json`) | For the notice dataset. |
| Report (nice to have) | QuestPDF (Community licence) plus a printable HTML view | PDF export. |
| Tests | xUnit, Moq, coverlet | Unit tests and coverage. |
| Source control | Git and a shared GitHub repo | Required evidence for the implementation mark. |

**Installed on this machine (verified):**

- .NET SDK 10.0.404 (only runtimes were present before).
- `dotnet-ef` 10.0.15.
- `dotnet-reportgenerator-globaltool`.
- VS Code extensions: C# Dev Kit, C#, SQLite viewer, Mermaid preview.
- Git 2.56 was already installed.
- A throwaway MVC and xUnit project built, restored and passed its test on the SDK.

**Teammate's machine:** run `powershell -ExecutionPolicy Bypass -File tools\setup-dev.ps1`.

**NuGet gotcha:** the newest EF Core and Identity packages (11.x) support only .NET 11 and fail to restore on net10.0. **Always add them with `--version "10.*"`**, for example `dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"`. The same applies to the `dotnet-ef` tool, which the setup script pins.

## 5. How the two of you stay independent

**Rule: neither member waits on the other until the integration day.** Four mechanisms make that work.

1. **Day-0 contract (joint, ~3 hours, the only pre-integration pairing).** You agree and freeze: the ERD v1, the entity classes and DbContext, a baseline migration, the route table, and a `DevAuth` stub. After that you work alone.
2. **`DevAuth` stub.** A development-only authentication scheme that signs you in as a seeded Employee or Customer through a config switch. Member A never needs Member B's login to work. Member B's real Identity is swapped in at integration.
3. **Own your own seed data.** Each member writes a seeder for their own tables. Member B seeds a few fake reviews and notices directly through the frozen entities, so the customer portal never waits for Member A's review screens.
4. **Own your own files.** Each member works in separate folders and extension points (§8). Shared files (`Program.cs`, layout) are touched only on Day 0 and at integration.

**Change protocol after the freeze:**

- Schema changes are **additive only** (new nullable columns or new tables).
- Log each one in `docs/contract-changes.md` with a one-line note.
- Never edit the other member's files.
- If you need something from the other's area, build a local stub, note it in `docs/integration-notes.md`, and resolve it on integration day.
- Merge to `develop` yourself once your own tests pass. The other member reviews afterwards, so review never blocks you.

## 6. Ownership split

| | **Member A: Research Workbench** (employee side) | **Member B: Access & Collaboration** (security, sharing, customer side) |
|---|---|---|
| Owns | Notice import, search, risk reviews, employee comments | Identity and roles, sharing, customer portal, customer comments, report, audit |
| Controllers | `NoticesController`, `SearchController`, `ReviewsController`, `SavedSearchController` | `AccountController`, `UsersController`, `ShareController`, `PortalController`, `FeedbackController`, `ReportController` |
| Tables (ERD) | `Notice`, `RiskReview`, `ReviewNotice`, `SavedSearch` | `AspNetUsers`/`Roles` (Identity), `Share`, `Comment`, `AuditLog` |
| Services | `NoticeImporter`, `SearchService`, `ReviewService` | `ShareService`, `AccessPolicy`, `CommentService`, `ReportService` |
| Unit tests | Search and ranking, importer parsing, review rules | Access rule (customer sees only shared), comment validation, share/revoke, report totals |

Balance: A carries import, search (including smart search) and the review workspace. B carries auth, sharing, the customer portal, comments, the report and audit. The report and the customer comment thread are B's, because they read A's frozen entities only.

**Scope ladder (cut from the bottom if time slips):**

| Priority | A | B |
|---|---|---|
| **Must** | Import dataset, keyword search, filters, notice detail, create review, add notices, employee comments | Login/roles, share a review with a customer, customer portal (read), customer comments, access control |
| **Should** | Sorting, pagination, saved searches, edit and remove notices in a review | Revoke share, employee sees customer comments, user management, audit log |
| **Could (nice to have)** | Smart search: synonyms, typo tolerance, relevance ranking, related notices | PDF report, unread-comment badge |

## 7. Task plan

Dates assume today is Thu 3 Dec 2026. If the deadline moves, keep the order and compress the middle.

### Phase 0: Joint kickoff (Thu 3 Dec, ~3 h)

| ID | Task | Done when |
|---|---|---|
| J1 | Create the GitHub repo, `main` and `develop` branches, `.gitignore`, `.editorconfig`, README run steps | Both can clone and push |
| J2 | Scaffold `Hms.Web` (MVC) and `Hms.Tests` (xUnit); add packages pinned to 10.x | `dotnet build` and `dotnet test` pass for both |
| J3 | Agree ERD v1, write entities, `AppDbContext`, one `IEntityTypeConfiguration` per entity, baseline migration | `dotnet ef database update` works for both |
| J4 | `DevAuth` stub and two seeded dev users (Employee, Customer) | Either can "log in" as either role |
| J5 | Layout shell with a nav partial per member (`_NavResearch`, `_NavCollab`), per-member DI extension methods called from `Program.cs` | App starts, both nav areas show |
| J6 | Route table (§8) and each member's list of 3–4 user stories (draft) | Written into `docs/contract.md` |

### Phase 1: Design and foundations (Fri 4 – Sun 6 Dec)

| Day | **Member A** | **Member B** |
|---|---|---|
| Fri 4 | **A1** Source the dataset, else generate ~300 realistic sample notices. Write user stories (3–4 detailed, MoSCoW ranked). Wireframes A1–A3: search, results, notice detail | **B1** User stories (3–4 detailed). Wireframes B1–B3: login/register, customer shared-findings list, shared finding view |
| Sat 5 | **A2** Wireframes A4–A6: review workspace, my reviews, selected notices with comments. ERD notes for A's tables. MVC class sketch for A. `INoticeSource` plus CSV/JSON importer and `NoticeSeeder` | **B2** Wireframes B4–B6: share management, customer-feedback view, report preview. ERD notes for B's tables. MVC class sketch for B. Identity wired behind the `Auth:UseDevAuth` switch |
| Sun 6 | **A3** Notices list and detail pages, pagination. `SearchService` v1 (keyword AND/OR) | **B3** Register, login, logout, password rules, role policies (`[Authorize(Roles=...)]`), access-denied page |

### Phase 2: Core features (Mon 7 – Wed 9 Dec)

| Day | **Member A** | **Member B** |
|---|---|---|
| Mon 7 | **A4** Filters (type, severity, manufacturer, date range) and sorting. `SearchService` unit tests | **B4** `ShareService` (grant, revoke, list) and `AccessPolicy.CanView(review, user)`. Unit tests for the access rule. Share management page |
| Tue 8 | **A5** Review workspace: create, edit, delete a `RiskReview`. "Add to review" from results. Relevance rating | **B5** Customer portal: list and read-only detail of shared findings, built against B's own seeded review data. Own-data-only check on every query |
| Wed 9 | **A6** Employee comments per selected notice. Findings summary. Validation and exception handling. Saved searches | **B6** Customer comments (add, validate, XSS-safe). Employee-side feedback page showing customer comments |

### Phase 3: Extras, hardening and tests (Thu 10 – Fri 11 Dec)

| Day | **Member A** | **Member B** |
|---|---|---|
| Thu 10 | **A7** Smart search: synonym dictionary, typo tolerance (edit distance), weighted relevance score, "related notices". Unit tests | **B7** Report: printable HTML and PDF export of a review. `AuditLog` for share, view, comment. User management |
| Fri 11 | **A8** Polish, error pages, code cleanup (rubric list below), unit tests to target. **Feature freeze, 18:00.** Manual test log: 20+ tests so far | **B8** Access-control hardening (try opening another customer's review by URL), polish, cleanup, unit tests to target. **Feature freeze, 18:00.** Manual test log: 20+ tests so far |

**Code-quality list from the rubric (do before the freeze):** correct indentation, no stray whitespace, no commented-out code, no old or unused variables, all variables declared, a brief comment per section. Run `dotnet format` before each merge.

### Phase 4: Integration, the first joint work since Day 0 (Sat 12 – Sun 13 Dec)

| Day | Joint task |
|---|---|
| Sat 12 | Merge `develop`. Swap `DevAuth` for Identity. Regenerate one clean migration. Combine seeders. Fix route links between A's review page and B's share page. Run the end-to-end scenario below. |
| Sun 13 | System test and bug-fix. Each person fixes defects in their own area. Run all tests, record results. Write the README and run steps. Dry-run the ZIP on a clean folder. |

**End-to-end scenario (must pass):**

1. Employee logs in and searches for a device.
2. Employee creates a review and adds three notices.
3. Employee comments on the notices.
4. Employee shares the review with Customer 1.
5. Customer 1 logs in and sees only that review.
6. Customer 1 adds a comment.
7. Customer 2 cannot open the review, including by direct URL.
8. Employee sees the customer's comment.
9. Employee exports the report.

### Phase 5: Reports and submission (Mon 14 – Wed 16 Dec)

| Day | **Member A** | **Member B** |
|---|---|---|
| Mon 14 | Individual report, own sections: requirements, wireframes, ERD, MVC, implementation evidence (GitHub screenshots, commit log), testing log and unit tests, maintenance plan, individual contribution | Same, for B's slice |
| Tue 15 | Peer-proofread the other's report for accuracy of shared facts only, then submit report PDF and ZIP by **18:00** | Same |
| Wed 16 | Buffer only. **Hard deadline 14:00.** Do not rely on it. | Buffer only |

**Report rule:** the two reports must be written separately. Shared facts (case study, final architecture) are fine, but the individual-contribution wording must be your own and must match the Git history.

## 8. Technical contract (frozen on Day 0)

**Repo layout**

```
hms/
  Hms.sln
  Hms.Web/
    Controllers/        (one file per controller, owned as in §6)
    Models/             (frozen entities from Day 0; ViewModels owned by their author)
    Data/               (AppDbContext, Configurations/, Migrations/, Seed/NoticeSeeder.cs (A), Seed/CollabSeeder.cs (B))
    Services/Research/  (A)
    Services/Collab/    (B)
    Views/<Controller>/
    Views/Shared/       (_Layout, _NavResearch (A), _NavCollab (B))
    Extensions/         ResearchModule.cs (A), CollabModule.cs (B)
  Hms.Tests/
    Research/ (A)   Collab/ (B)
  docs/   contract.md, contract-changes.md, integration-notes.md, test-log-A.md, test-log-B.md
  tools/  setup-dev.ps1
```

**Entities (ERD v1, to be refined on Day 0):**

| Entity | Key fields | Owner |
|---|---|---|
| `Notice` | Id, ExternalRef, Title, Manufacturer, DeviceName, DeviceCategory, NoticeType (Safety/Recall), Severity, DatePublished, Source, Summary, ActionRequired, SourceUrl | A |
| `RiskReview` | Id, Title, Description, DeviceUnderReview, Status (Draft/Shared/Closed), CreatedById, CreatedAt, UpdatedAt | A |
| `ReviewNotice` | ReviewId, NoticeId (composite key), Relevance, EmployeeComment, AddedAt | A |
| `SavedSearch` | Id, OwnerId, Name, QueryJson, CreatedAt | A |
| `ApplicationUser` (Identity) | Id, DisplayName, Organisation, Role (Employee/Customer) | B |
| `Share` | Id, ReviewId, CustomerId, SharedById, SharedAt, RevokedAt | B |
| `Comment` | Id, ReviewId, NoticeId (nullable), AuthorId, AuthorRole, Text, CreatedAt | B |
| `AuditLog` | Id, UserId, Action, ReviewId, Timestamp | B |

**Relationships:** one `RiskReview` has many `ReviewNotice` rows, and one `Notice` appears in many reviews (many-to-many through `ReviewNotice`). One `RiskReview` has many `Share` rows, so it can be shared with several customers. One `RiskReview` has many `Comment` rows, optionally tied to one notice.

**Routes:**

| Area | Route | Owner |
|---|---|---|
| Search and notices | `/Notices`, `/Notices/Details/{id}`, `/Search` | A |
| Reviews | `/Reviews`, `/Reviews/Details/{id}`, `/Reviews/Create` | A |
| Sharing | `/Share/Manage/{reviewId}` (A's review page only *links* here) | B |
| Customer portal | `/Portal`, `/Portal/Review/{id}` | B |
| Feedback | `/Feedback/Review/{reviewId}` | B |
| Report | `/Report/Review/{reviewId}` | B |
| Account | `/Account/Login`, `/Account/Register` | B |

## 9. Testing plan

- **Unit tests (xUnit):** each member writes their own and keeps them in their own folder. Target **15+ each** covering normal, boundary and error cases.
  - A: search matching and ranking, empty or very long queries, importer rejects malformed rows, review rules (duplicate notice, empty title).
  - B: customer cannot read an unshared or revoked review, a share is idempotent, a comment is rejected when empty or over the length limit, report totals are correct.
- **Manual tests:** each member keeps a log with columns *ID, area, steps, expected, actual, pass/fail, defect/fix*. Target **40+ each**. Include normal, boundary and error cases, and **keep the failures**. The rubric rewards investigated failures, not a clean sheet.
- **Cross-role security tests (joint, Sun 13):** direct URL to another customer's review, customer hitting an employee route, expired session, script text in a comment.
- **Coverage:** `dotnet test --collect:"XPlat Code Coverage"`, then `reportgenerator`, for a screenshot in the report.

## 10. Git and evidence workflow

- Branches: `main` (releases only), `develop` (integration), and `feature/a-*` and `feature/b-*` per member.
- Commit small and often, with meaningful messages (for example "Add keyword AND/OR search with unit tests"). The assessors read the history.
- Each member authors their own commits under their own name and email. No pair-committing under one account.
- Take dated screenshots of your commits and PRs for the report as you go.

## 11. Risks

| Risk | Likelihood | Mitigation |
|---|---|---|
| Dataset not available or an unexpected format | Medium | Importer behind `INoticeSource`. Sample data until the real one arrives. Ask on day 1. |
| 13 days is short for two people | High | The Must / Should / Could ladder in §6. Freeze features on Fri 11. Nice-to-haves are cut first. |
| Merge conflicts in shared files | Medium | Separate folders, per-member DI modules and nav partials, one config class per entity. Shared files only change on Day 0 and Sat 12. |
| Migration conflicts | Medium | Baseline migration on Day 0, additive-only changes afterwards, regenerate one clean migration at integration. |
| Auth swap breaks things on integration day | Medium | `DevAuth` and Identity share the same role names and claims, agreed on Day 0. |
| Marker cannot run the ZIP | Medium | README with exact steps, the SQLite file created and seeded on first run, SDK version stated, a dry run from a clean folder on Sun 13. |
| One member falls behind | Medium | The ladder lets the other member's Must items still ship. Check in 15 minutes each day, without making any task wait on it. |
| Unequal Git evidence | Low | Keep commits per member balanced. Each member owns an equal-sized slice. |

## 12. Definition of done (per feature)

1. Works against the member's own seed data under `DevAuth`.
2. Input validated and errors handled (no unhandled exception pages).
3. Unit tests written and passing, manual tests logged.
4. `dotnet format` run, no commented-out code, brief section comments.
5. Merged to `develop`.

## 13. Final submission checklist

- [ ] Individual report ≤ 15 pages, on the Canvas template, PDF or DOCX (not zipped)
- [ ] ZIP of the full application (no `bin/` or `obj/`), with README and run steps
- [ ] App builds and runs from a clean extract, and the seeded database works
- [ ] GitHub history, screenshots and unit test results in the report
- [ ] Wireframes (4–6), ERD, MVC class diagram and user stories in the report
- [ ] Test log with expected/actual/pass-fail, plus failures explained
- [ ] Maintenance plan and individual contribution sections
- [ ] Submitted by **Tue 15 Dec 18:00**, deadline Wed 16 Dec 14:00
