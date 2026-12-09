# Phase 2 integration log

Branch: `integration/phase-2`. Goal: combine Member A's and Member B's work, switch from DevAuth to real login, prove the whole scenario works, and prepare the submission.

## What was done

| # | Step | Result |
|---|---|---|
| 1 | Combined both feature trees on top of the Phase 0 scaffold (dry run as a real `git merge` in a scratch clone first) | **0 conflicts**: the two members touched 0 common files |
| 2 | Build and unit tests on the combined code | 0 errors, 0 warnings; 198 tests green |
| 3 | Switched `Auth:UseDevAuth` to `false` in `Hms.Web/appsettings.json` | Real Identity login now used by default; the dev user menu disappears |
| 4 | Added an integration test project area `Hms.Tests/Integration` (real app, real login, temp SQLite file, real dataset): the end-to-end scenario plus security tests | 26 integration tests, all green |
| 5 | Code-quality gate: `dotnet format --verify-no-changes`, zero build warnings, search for TODOs / commented-out code / `Html.Raw` | Clean (see "Fixes" below) |
| 6 | Packaging: `tools/make-submission.ps1`, then a dry run from a clean extract | Builds, 224 tests green (220 at the time of the dry run), creates and seeds its own database, home and login pages serve |
| 7 | Report-support documents: combined design pack, maintenance plan draft, joint security test script | `docs/report-support/`, `docs/testing/cross-role-tests.md` |
| 8 | **UI refresh** (see below): new design system, navbar, dashboard home page, friendly error page, mobile-friendly tables | 4 new integration tests; checked with headless-browser screenshots at desktop and 390px phone width |

Total automated tests on the integrated branch: **224** (the 198 from the two branches plus 26 integration tests).

## Automated end-to-end scenario (`EndToEndScenarioTests`)

Real HTTP, real cookie login, real anti-forgery tokens, real dataset:

1. Employee logs in and searches "tracheal" (finds notices).
2. Creates a review and adds three notices.
3. Rates a notice, comments, and writes findings (verified on the details page).
4. Shares with Customer 1.
5. Customer 1 sees the review and the employee's comment, and posts a comment.
6. Customer 2 gets 404 on the review URL and does not see it listed.
7. Employee sees the customer's comment, replies; the customer sees the reply; the report page renders; the PDF has a valid `%PDF` header.
8. Employee revokes Customer 1; Customer 1 now gets 404.

## Automated security tests (`SecurityIntegrationTests`)

Anonymous users are redirected to login on 7 protected URLs; customers are denied 7 employee URLs; an employee is denied the customer portal; a customer can open only shared reviews and gets 404 for every other id from 1 to 20 (customer 2 gets 404 for all); a POST without an anti-forgery token is rejected (400); a `<script>` comment is shown HTML-encoded; a 2001-character comment is rejected; wrong password fails and an open-redirect return URL is ignored; registration always creates a Customer even if the form claims `Role=Employee`.

## Fixes made during Phase 2

| Item | Detail |
|---|---|
| Line endings | The new test files, and the generated `InitialCreate` migration, used LF and a BOM. `.editorconfig` requires CRLF without BOM, so they were converted. `dotnet format --verify-no-changes` now passes for the whole solution. |
| `appsettings.json` | `UseDevAuth` is `false`. |
| `Hms.Tests.csproj` | Added `Microsoft.AspNetCore.Mvc.Testing 10.*` for the integration tests. |

No code written by Member A or Member B had to change.

## Known limitations (honest list for the reports)

- **Code coverage was not measured.** `coverlet.collector` (6.0.4 and 10.1.1) and `dotnet-coverage` produced empty or test-only results for `Hms.Web` on .NET 10 in this environment. Do not quote a coverage percentage unless you obtain one yourself.
- **Not checked in a real browser.** Everything was checked through HTTP responses and HTML. Layout, responsiveness, the JavaScript (confirm prompts, character counter, double-submit lock, select-all) and the PDF in a viewer still need a manual look.
- **Manual test scripts have not been run by hand.** `docs/testing/manual-tests-a.md`, `manual-tests-b.md` and `cross-role-tests.md` contain expected results only.
- **Deleting a shared review** also deletes its shares and customer comments (database cascade). A warns before deleting. A team decision could instead block deletion while shares are active.
- **Replies are not addressed to one customer**: every customer with access sees an employee reply.
- **Employee audit page** shows only the signed-in employee's own reviews and actions; there is no admin role.
- The import skips 33 duplicate recall numbers in the dataset (583 imported from 616 rows) because the recall number is a unique key.

## UI refresh (Phase 2)

Goal: a more professional, consistent look without editing any file owned by Member A or Member B (so their branches still merge cleanly).

| Area | Change | Files (all shared) |
|---|---|---|
| Design system | One stylesheet re-points Bootstrap at a clinical blue-teal palette and restyles cards, tables, forms, buttons, alerts, badges, pagination, dropdowns and comment threads, so every existing page is improved at once | `wwwroot/css/site.css` |
| Layout and navigation | Branded sticky navbar with a shield mark, pill links with an active-page highlight, signed-in user pill, skip-to-content link, sticky footer, favicon | `Views/Shared/_Layout.cshtml`, `_DevSwitcher.cshtml`, `wwwroot/js/site.js` |
| Home page | Role-aware dashboard: hero, dataset statistics and recent reviews for employees, shared reviews for customers, a call to action for visitors, and a "how it works" strip | `Controllers/HomeController.cs`, `Models/ViewModels/Home/HomeViewModel.cs`, `Views/Home/Index.cshtml` |
| Error page | Friendly message instead of the template's developer text | `Views/Shared/Error.cshtml` |
| Mobile | Navbar collapses, cards reflow, wide result tables scroll sideways with a readable notice column | `site.css` |
| Accessibility | Visible focus rings, skip link, `aria-current` on the active link, reduced-motion support, contrast checked on the palette | `site.css`, `_Layout.cshtml` |

The home page reads the customer's own active shares directly (same rule as the portal), and tests prove a customer never sees another customer's reviews there (`HomePageTests`).

Not checked: real devices, other browsers than Edge, and screen readers.

## Final polish (6 Dec 2026)

- Manual walkthrough (17 steps, employee and customer roles) was run by the team: all steps passed.
- `docs/report-support/screenshots/`: 17 PNG screenshots (employee pages, customer pages, the unshared-review 404, two phone-width pages). Taken from a throw-away copy of the app with dev sign-in, so no real accounts appear.
- `docs/report-support/diagrams/`: `erd.png` and `mvc.png` rendered with Graphviz from `erd.dot` and `mvc.dot` (re-run `dot -Tpng -Gdpi=150 erd.dot -o erd.png` to regenerate). Redraw or restyle them for the report if the template needs a different look.
- Quality gate re-run: `dotnet format --verify-no-changes` clean, 224 of 224 tests pass, submission ZIP built (4.45 MB, 327 files, no database, bin, obj or ref folders).
