# Sprint log: Member A (Research Workbench)

Stories led: US1, US2, US3, US4, US5, US6 (see `product-backlog.md`). Branch: `feature/member-a-research`.
Every sprint was built and demoed with the DevAuth employee (`emp-0001`) against the real FDA dataset (616 data rows, 583 unique recall numbers).

## Sprint 1: foundations (US1 search, US3 notice details, dataset import)

**Goal:** a walking skeleton of the main flow: the dataset is in the database, the employee can search it, open a notice, and see the "Add to review" action.

| Task | Story | Files |
|---|---|---|
| Inspect the Excel file (header names, blank row 2, text dates, class stored as text or number, 33 repeated recall numbers) | US1 | n/a (throwaway console check) |
| `INoticeSource` and `ExcelNoticeSource` (ClosedXML, columns found by header name, tolerant date and class parsing) | US1 | `Services/Research/INoticeSource.cs`, `ExcelNoticeSource.cs` |
| `NoticeImporter` returning an `ImportSummary` (rows read, imported, skipped duplicate, skipped invalid) | US1 | `Services/Research/NoticeImporter.cs`, `ImportSummary.cs` |
| `NoticeSeeder` (order 10, idempotent, plus one demo review) registered in `ResearchModule` | US1 | `Data/Seed/NoticeSeeder.cs`, `Extensions/ResearchModule.cs` |
| `SearchService` v1: multi-word AND keyword search over six fields, parameterised and case-insensitive | US1 | `Services/Research/SearchService.cs`, `NoticeQueryExtensions.cs` |
| `SearchController` and `NoticesController` (list, details, 404 page) with views | US1, US3 | `Controllers/SearchController.cs`, `NoticesController.cs`, `Views/Search/*`, `Views/Notices/*` |
| Class explained in plain English, dates formatted, "Add to review" form on the details page | US3 | `Services/Research/RecallClassInfo.cs`, `Views/Notices/Details.cshtml` |
| Importer and search unit tests | US1 | `Hms.Tests/Research/NoticeImporterTests.cs`, `SearchServiceTests.cs` |

**Demoed:** app start imports 583 notices (33 duplicates skipped, 0 invalid); `/Search?q=tracheal tube` shows 94 notices with a count; a nonsense keyword shows the friendly empty state; `/Notices/Details/{id}` shows every field with the class explained; `/Notices/Details/99999` gives a 404 page.

**Retrospective:** reading columns by header name and checking the real file first paid off (blank row, text dates and 33 duplicate recall numbers would all have broken a naive import); next time write the importer tests before the first run on the real file.

## Sprint 2: core stories (US2 filters/sort/paging/saved searches, US4 reviews, US5 comments and findings)

**Goal:** every Must story works end to end for an employee.

| Task | Story | Files |
|---|---|---|
| Filters (class, product code, firm, posted date range, ongoing/terminated), four sort orders, paging of 20 that keeps the query string | US2 | `Models/ViewModels/Research/SearchCriteria.cs`, `Services/Research/NoticeQueryExtensions.cs`, `Views/Search/_Results.cshtml`, `_Pager.cshtml` |
| Saved searches: criteria as JSON in `QueryJson`, list, re-run, delete, owner check, limit of 50 | US2 | `Services/Research/SavedSearchService.cs`, `SearchCriteriaSerializer.cs`, `Controllers/SavedSearchController.cs`, `Views/SavedSearch/Index.cshtml` |
| `ReviewService`: create, edit, delete, add notices (no duplicates), remove, rate, comment, findings, status Draft/Closed; owner check on every method | US4, US5 | `Services/Research/ReviewService.cs`, `IReviewService.cs`, `OperationResult.cs` |
| `ReviewsController` and views: list with counts and status, workspace page with per-notice rating and comment forms, findings summary by relevance, links to B's pages | US4, US5 | `Controllers/ReviewsController.cs`, `Views/Reviews/*` |
| "Add selected to review" (checkbox multi-select on Search and Notices pages) and "Add to review" (details page), both posting to `Reviews/AddNotices` with a local-only return URL | US4 | `Views/Search/_Results.cshtml`, `Views/Notices/Details.cshtml`, `wwwroot/js/research.js` |
| Unit tests for filters, sorting, paging boundaries, review rules and saved searches | US2, US4, US5 | `Hms.Tests/Research/SearchServiceTests.cs`, `ReviewServiceTests.cs`, `SavedSearchTests.cs` |

**Demoed:** filter by class I plus ongoing; page 2 of a sorted search keeps the filters in the pager links; save a search, re-run it from "My saved searches", delete it; create a review, add three notices from the Search page and one from a details page, add the same one again (rejected with a message), rate one High, write a comment containing `<script>` (shown as text), save findings, close the review; another review id in the URL gives 404; a customer account gets 403.

**Retrospective:** putting every rule behind `OperationResult` kept the controllers thin and made the rules easy to unit test; I should have added the shared "not found" page earlier because the first version returned blank 404 responses.

## Sprint 3: extras and hardening (US6 smart search, validation, error handling, polish)

**Goal:** the Could story (smart search) plus hardening of everything built so far.

| Task | Story | Files |
|---|---|---|
| Synonym dictionary (43 groups of medical device terms, multi-word phrases supported) | US6 | `Services/Research/Smart/SynonymDictionary.cs` |
| Tokeniser with light plural stemming; Levenshtein distance with early exit (1 typo for 4-6 letters, 2 for longer) | US6 | `Smart/TextNormaliser.cs`, `Smart/TextDistance.cs` |
| Cached notice index and vocabulary (singleton, rebuilt only if the notice count changes) | US6 | `Smart/NoticeIndex.cs`, `Smart/NoticeIndexCache.cs` |
| `SmartSearchService`: query parsing, typo fix, synonym expansion, weighted scoring (trade name 5, product code name 4, description 3, reason 2, firm 1), ranking, "matched" explanation, fall back to "some terms" when nothing matches all | US6 | `Smart/SmartQueryParser.cs`, `SmartSearchService.cs` |
| "Related notices" on the details page (top 5 by shared distinctive terms and same product code) | US6 | `Smart/SmartSearchService.cs` (`GetRelatedAsync`), `Views/Notices/Details.cshtml` |
| Hardening: friendly 404 page, server-side validation of every input, `ValidateAntiForgeryToken` on every POST, local-only return URLs, try/catch around database failures, accessibility pass (labels, captions, aria-live) | all | `Services/Research/ControllerExtensions.cs`, all controllers and views |
| Smart search tests and 25+ manual test cases | US6 | `Hms.Tests/Research/SmartSearchTests.cs`, `docs/testing/manual-tests-a.md` |

**Demoed:** "pacemakr" (typo) and "pacemaker" both return 22 notices and the typo one explains "matched pacemaker (typo fixed)"; "respirator" finds ventilator notices through a synonym; "stitch" finds suture notices; each result shows its score and a "Matched: ..." line; the details page of a notice lists related notices with the shared terms.

**Retrospective:** an in-memory index made scoring fast without any database changes, but the synonym list needs curation by someone who knows the domain; a possible next step is to let employees add their own synonyms.

## Integration notes

Nothing in a frozen file or in Member B's area was changed. Points to check at the merge:

1. **Status `Shared`:** A never sets it and never changes a review that is already `Shared` (status changes are refused with a message; editing comments, findings and notices keeps it). B's code is the only thing that moves a review in or out of `Shared`. If B wants a revoked-last-share review to go back to `Draft`, that is B's code.
2. **Deleting a shared review:** `DeleteBehavior.Cascade` on `Share` and `Comment` means deleting a review also removes its shares and comments. A shows a warning on the delete page when the status is `Shared`. B may want a different rule (for example blocking deletion while shares are active).
3. **Seeding:** `NoticeSeeder` (order 10) imports the notices and creates one demo review owned by `emp-0001` titled "Demo: tracheal tube cuff recalls". B's `CollabSeeder` (order 20) should find the notices already present and reuse them. A does not create any `DEMO-` notices.
4. **Plain links:** the review page links to `/Share/Manage/{id}`, `/Feedback/Review/{id}` and `/Report/Review/{id}` as plain URLs; on this branch they show the baseline placeholder page.
5. **Authorisation:** controllers use `[Authorize(Policy = Policies.EmployeeOnly)]`, so they depend on the policies registered in `CollabModule`. They were tested under DevAuth only; with real login (`UseDevAuth` false) no code change is expected.
6. **Test project:** `Hms.Tests` reaches ClosedXML through the project reference and reads the dataset copied to the output folder by the existing `Hms.Web.csproj` rule; no csproj change was needed.
7. **Shared partials:** my views share the partials `Views/Search/_Alerts`, `_Assets`, `_ClassBadge`, `_Pager`, `_Results` and `NotFound.cshtml`. They are inside folders A owns.
