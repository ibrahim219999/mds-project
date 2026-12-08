# Sprint log: Member B (Access and Collaboration)

Stories led by Member B: US7 (login and roles), US8 (share and revoke), US9 (customer portal), US10 (customer comments), US11 (feedback and replies), US12 (report). Cross-cutting: audit log, access-control hardening, unit tests, manual tests. Everything lives on `feature/member-b-collaboration` and touches only the files Member B owns in `docs/contract.md` section 2.

## Sprint 1: foundations (US7, first cut of US8)

**Goal:** real accounts and roles work end to end, and an employee can share a review with a customer.

**Tasks**

1. Replace the placeholder `AccountController`: Login, Logout, Register (customer only), AccessDenied.
2. Use `SignInManager` with lockout on failure and `Url.IsLocalUrl` return-URL protection.
3. `UserAdminService` (create customer account, list customers) and `UsersController` (employee only: list, create).
4. `ShareService` (share, revoke, manage page model) and `ShareController.Manage/Add/Revoke`.
5. `AuditService` and the `AuditLog` writes for share and revoke.
6. `_NavCollab` (log in/out, register, Shared with me, Customers menu), `CollabModule` registrations.
7. `CollabDevAuthHandler` so wrong-role access shows the access denied page in DevAuth mode too.
8. Unit tests for sharing rules and account creation.

**Stories and files**

- US7: `Controllers/AccountController.cs`, `Controllers/UsersController.cs`, `Services/Collab/UserAdminService.cs`, `CustomerQueries.cs`, `CollabDevAuthHandler.cs`, `Views/Account/*`, `Views/Users/Index|Create`, `Models/ViewModels/Collab/LoginViewModel.cs`, `RegisterViewModel.cs`, `CustomerListItem.cs`.
- US8 (first version): `Controllers/ShareController.cs`, `Services/Collab/ShareService.cs`, `AuditService.cs`, `Views/Share/Manage.cshtml`, `Models/ViewModels/Collab/ShareManageViewModel.cs`.
- Shared: `Extensions/CollabModule.cs`, `Views/Shared/_NavCollab.cshtml`, `wwwroot/js/collab.js`, `wwwroot/css/collab.css`.

**Demo:** with `Auth__UseDevAuth=false`, log in as the employee and as a customer, register a new customer, get access denied on an employee page, lock an account with five wrong passwords, and try `returnUrl=https://evil.example/` (stays on this site). As the employee, share a review with a customer and revoke it.

**Design decisions:** self-registration cannot choose a role (the service always assigns `Customer`); the login error is identical for wrong password and unknown email; re-sharing after a revoke adds a new `Share` row (history is kept); revoking the last active share returns a `Shared` review to `Draft` and never touches `Closed`.

**Retrospective:** the baseline DevAuth handler returns bare 401/403 responses, so a customer opening an employee page got a blank 403 instead of the access denied page. Fixed with a small subclass registered in my own module instead of editing frozen `Auth/*`. Next sprint: write the access rule as one method before writing any customer page.

## Sprint 2: core stories (US9, US10, revoke)

**Goal:** a customer sees only what is shared with them, read-only, and can comment.

**Tasks**

1. `AccessPolicy.CanCustomerViewAsync` (the single rule) and `IsReviewOwnerAsync`.
2. `PortalService` and `PortalController`: list of own active shares, read-only review page (findings, all key notice fields, relevance badge, employee comment per notice, comment thread).
3. `CommentService.AddCustomerCommentAsync`: trim, 1 to 2000 characters, notice must belong to the review, author role set by the server.
4. Comment form with notice dropdown and character counter (`collab.js`); comments HTML-encoded.
5. Friendly 404 page used for "not found" and "not yours"; `no-store` caching on portal pages.
6. Audit entries for views and comments.
7. Unit tests for the access rule, comments and portal queries.

**Stories and files**

- US9: `Controllers/PortalController.cs`, `Services/Collab/AccessPolicy.cs`, `PortalService.cs`, `CommentMapper.cs`, `Views/Portal/Index|Review|NotFound|_CommentThread`, `Models/ViewModels/Collab/PortalModels.cs`.
- US10: `Services/Collab/CommentService.cs`, `Models/ViewModels/Collab/CommentModels.cs`, `CommentRules.cs`.
- Revoke completed: revoked customer gets 404 on the next request.

**Demo:** customer1 opens the shared demo review and posts a comment on a notice; customer2 requesting the same URL gets 404; the employee revokes and customer1's next request is 404; a `<script>` comment is displayed as text.

**Design decisions:** a customer sees the employee's comments plus their own, never another customer's comments (so two customers sharing one review do not leak to each other); notice and review ids from the URL are never trusted without passing through `IAccessPolicy`.

**Retrospective:** testing with curl found that a POST from a customer with no form on the current page has no antiforgery token (400), which is correct but confusing in the manual script, so the manual tests explain where to get a token. Next sprint: keep the employee-side services behind the same ownership check.

## Sprint 3: extras and hardening (US11, US12, audit, tests)

**Goal:** employees see and answer customer comments, hand over a report, and the whole slice survives an abuse pass.

**Tasks**

1. `FeedbackService` and `FeedbackController`: overview, per-review thread, reply (role Employee), mark all or one as read.
2. Unread count in the navbar (`ICommentService.CountUnreadAsync` injected into `_NavCollab`).
3. `ReportService`, `ReportPdfRenderer` (QuestPDF Community licence) and `ReportController` (HTML report with print stylesheet, `/Report/Pdf/{id}`).
4. Audit log page (`/Users/Audit`): paged, filter by review, only the employee's own reviews and actions.
5. `CollabSeeder` (order 20): six DEMO- notices if none exist, a shared demo review for customer1 with comments from both roles, and a private draft review.
6. Security headers through an `IStartupFilter`, security pass (below), `dotnet format`, documents.
7. Unit tests for feedback, report, audit, seeder and account service (83 test cases in `Hms.Tests/Collab`).

**Stories and files**

- US11: `Controllers/FeedbackController.cs`, `Services/Collab/FeedbackService.cs`, `Views/Feedback/*`, `Models/ViewModels/Collab/FeedbackModels.cs`.
- US12: `Controllers/ReportController.cs`, `Services/Collab/ReportService.cs`, `ReportPdfRenderer.cs`, `Views/Report/Review.cshtml`, `Models/ViewModels/Collab/ReportViewModel.cs`.
- Audit: `Views/Users/Audit.cshtml`, `Models/ViewModels/Collab/AuditPageViewModel.cs`.
- Seeding: `Data/Seed/CollabSeeder.cs`. Tests: `Hms.Tests/Collab/*`. Docs: `docs/design/member-b/*`, `docs/testing/manual-tests-b.md`.

**Security pass (done by running the app and by unit tests):** customer2 and customer1 requesting each other's or the draft review (404); revoked share (404 on next request); employee route as customer (access denied); anonymous (login redirect); POST without antiforgery token (400) on comment, share, revoke, reply, logout, register; `<script>` comment (stored verbatim, shown encoded); 2001-character comment and whitespace-only comment (rejected, input kept); notice id from another review (rejected); customer2 posting a comment to a review not shared with them (404); registration with an extra `Role=Employee` form field (ignored, account is a Customer); open-redirect return URLs (`https://...`, `//...`) ignored; five failed logins lock the account.

**Demo:** employee reads the unread badge, replies, marks as read, opens the report and downloads the PDF, then filters the audit log by review.

**Retrospective:** the PDF unit test failed at first because QuestPDF requires the licence tier to be declared before the first document; it is now declared once in the renderer, so tests and the app behave the same. Next time: add the audit log from the first sprint instead of retrofitting it in sprint 2, and decide the comment-visibility rule in the backlog rather than in code.

## Integration notes

Things to know and do at the Phase 2 merge. No frozen file had to change.

| Topic | What is stubbed or assumed | What must happen at merge |
|---|---|---|
| Authentication mode | Everything is built and tested in DevAuth mode and again with `Auth__UseDevAuth=false`. | Set `"Auth": { "UseDevAuth": false }` in `appsettings.json` (frozen shared file, one line). With it off, "Log out", "Log in" and "Register" in the navbar become active. `CollabDevAuthHandler` is only registered while DevAuth is on and can be deleted later. |
| Review status rule | `ShareService` sets `Draft` to `Shared` on the first active share, returns `Shared` to `Draft` when the last active share is revoked, and never changes `Closed`. | Tell Member A: do not rely on `Shared` for anything but display; A already treats `Shared` and `Closed` as editable. If A adds a "Close review" action it should not be undone by B (it is not). |
| DEMO notices versus the real dataset | `CollabSeeder` inserts six `DEMO-` notices only if the Notices table is empty; otherwise it reuses the first four existing notices. | Seeders run in order (A's `NoticeSeeder` is 10, B's is 20), so on the merged branch the real dataset is imported first and no DEMO notices are created. **Delete any old local `hms.db`** that was created on B's branch first: it already contains DEMO notices, so A's "import if empty" check would skip the real import. |
| Links into Member A's pages | `Share/Manage` links to `/Reviews` and `/Reviews/Details/{id}`; Feedback and Report pages link to `/Share/Manage/{id}`. | Those A routes are placeholders on this branch; they work after the merge. A's review page should link to `/Share/Manage/{id}`, `/Feedback/Review/{id}`, `/Report/Review/{id}` (contract section 4). |
| Flash messages | `_Layout` does not render `TempData`, so each Collab page renders its own via `Views/Account/_Flash.cshtml`. | Optional: Member A may reuse the same partial path, or the layout could render it once. |
| Page-level CSS | `_Layout` has no styles section, so each Collab view includes `collab.css` with a `<link>` in the body. | None. |
| Comment visibility | A customer sees the employee's comments and their own only. Employee replies cannot be addressed to one customer (no column for it), so a reply is visible to every customer who has the review shared. The reply form says so. | Possible future change: add a nullable `Comment.RecipientId` (needs the additive contract change process). |
| Duplicate-share protection | The schema has no unique index for (`ReviewId`, `CustomerId`) with `RevokedAt` null; `ShareService` serialises check-then-insert within the process. All reads use "any active row", so a duplicate could not grant extra access. | If the app ever runs on several servers, add a filtered unique index through the contract change process. |
| Audit visibility | The audit page shows entries for the signed-in employee's own reviews and their own actions. Customer self-registrations are logged with the new customer as the user, so they are not shown to employees. | Decide whether employees should see all audit rows; a role such as `Admin` does not exist in the contract. |
| Removed file | `Hms.Tests/Collab/.gitkeep` was deleted because the folder now has real files. | None. |
| Security headers | Added from `CollabModule` with an `IStartupFilter` (no `Program.cs` change): nosniff, DENY framing, same-origin referrer. | None. A Content-Security-Policy was not added because the shared layout has an inline importmap script. |
| Error page | `Home/Error` (frozen, shared) still shows the template's development text. | Member A or the team lead may tidy this view; Collab pages use their own 404 view and never rely on it. |
