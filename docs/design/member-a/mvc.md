# MVC design: Member A (Research Workbench)

Controllers are thin: they bind and validate input, call one service, and choose a view or a redirect. Business rules live in the services (each behind an interface and injected), so they can be unit tested without a web server. View models carry only what a view needs. Every controller has `[Authorize(Policy = Policies.EmployeeOnly)]`.

## Class diagram

```mermaid
classDiagram
    direction LR

    class SearchController {
        +Index(SearchCriteria) IActionResult
    }
    class NoticesController {
        +Index(int page) IActionResult
        +Details(int id) IActionResult
    }
    class ReviewsController {
        +Index() IActionResult
        +Details(int id) IActionResult
        +Create(ReviewInput) IActionResult
        +Edit(int id, ReviewInput) IActionResult
        +Delete(int id) IActionResult
        +AddNotices(AddNoticesInput) IActionResult
        +RemoveNotice(int id, int noticeId) IActionResult
        +UpdateNotice(int id, int noticeId, ReviewNoticeInput) IActionResult
        +SaveFindings(int id, FindingsInput) IActionResult
        +SetStatus(int id, ReviewStatus) IActionResult
    }
    class SavedSearchController {
        +Index() IActionResult
        +Save(SaveSearchRequest) IActionResult
        +Run(int id) IActionResult
        +Delete(int id) IActionResult
    }

    class ISearchService {
        <<interface>>
        +SearchAsync(SearchCriteria, pageSize) SearchResult
        +GetProductCodesAsync() ProductCodeOption[]
    }
    class SearchService
    class ISmartSearchService {
        <<interface>>
        +SearchAsync(SearchCriteria, pageSize) SearchResult
        +GetRelatedAsync(noticeId, take) RelatedNotice[]
    }
    class SmartSearchService
    class SmartQueryParser
    class SynonymDictionary
    class NoticeIndexCache
    class NoticeIndex
    class TextNormaliser
    class TextDistance
    class INoticeService {
        <<interface>>
        +GetDetailsAsync(noticeId, employeeId) NoticeDetailsViewModel
    }
    class NoticeService
    class IReviewService {
        <<interface>>
        +ListAsync(ownerId)
        +GetDetailsAsync(reviewId, ownerId)
        +CreateAsync(ownerId, ReviewInput)
        +UpdateAsync(reviewId, ownerId, ReviewInput)
        +DeleteAsync(reviewId, ownerId)
        +AddNoticesAsync(reviewId, ownerId, noticeIds)
        +RemoveNoticeAsync(reviewId, ownerId, noticeId)
        +UpdateNoticeAsync(reviewId, ownerId, noticeId, ReviewNoticeInput)
        +SaveFindingsAsync(reviewId, ownerId, text)
        +SetStatusAsync(reviewId, ownerId, status)
    }
    class ReviewService
    class ISavedSearchService {
        <<interface>>
        +ListAsync(ownerId)
        +SaveAsync(ownerId, name, SearchCriteria)
        +GetAsync(id, ownerId)
        +DeleteAsync(id, ownerId)
    }
    class SavedSearchService
    class SearchCriteriaSerializer
    class INoticeSource {
        <<interface>>
        +Read() NoticeReadResult
    }
    class ExcelNoticeSource
    class NoticeImporter
    class NoticeSeeder
    class OperationResult

    class SearchCriteria
    class SearchResult
    class NoticeListItem
    class NoticeDetailsViewModel
    class ReviewDetailsViewModel
    class ReviewListItem
    class ReviewInput

    class Notice
    class RiskReview
    class ReviewNotice
    class SavedSearch
    class AppDbContext

    SearchController --> ISearchService
    SearchController --> ISmartSearchService
    SearchController --> IReviewService
    NoticesController --> ISearchService
    NoticesController --> INoticeService
    NoticesController --> IReviewService
    ReviewsController --> IReviewService
    SavedSearchController --> ISavedSearchService

    ISearchService <|.. SearchService
    ISmartSearchService <|.. SmartSearchService
    INoticeService <|.. NoticeService
    IReviewService <|.. ReviewService
    ISavedSearchService <|.. SavedSearchService
    INoticeSource <|.. ExcelNoticeSource

    SmartSearchService --> ISearchService : empty query
    SmartSearchService --> SmartQueryParser
    SmartSearchService --> NoticeIndexCache
    SmartQueryParser --> SynonymDictionary
    SmartQueryParser --> NoticeIndex
    SmartQueryParser --> TextDistance
    NoticeIndexCache --> NoticeIndex
    NoticeIndex --> TextNormaliser
    NoticeService --> ISmartSearchService : related notices
    SavedSearchService --> SearchCriteriaSerializer
    NoticeSeeder --> NoticeImporter
    NoticeImporter --> INoticeSource

    SearchService --> AppDbContext
    SmartSearchService --> AppDbContext
    NoticeService --> AppDbContext
    ReviewService --> AppDbContext
    SavedSearchService --> AppDbContext
    NoticeImporter --> AppDbContext
    ReviewService ..> OperationResult
    SavedSearchService ..> OperationResult

    AppDbContext --> Notice
    AppDbContext --> RiskReview
    AppDbContext --> ReviewNotice
    AppDbContext --> SavedSearch
    RiskReview "1" --> "*" ReviewNotice
    Notice "1" --> "*" ReviewNotice

    SearchService ..> SearchResult
    SearchResult o-- NoticeListItem : items
    NoticeService ..> NoticeDetailsViewModel
    ReviewService ..> ReviewDetailsViewModel
    ReviewService ..> ReviewListItem
    SearchController ..> SearchCriteria
    ReviewsController ..> ReviewInput
```

## Views, actions, services and models

| View | Controller action | Services used | Models / view models |
|---|---|---|---|
| `Views/Search/Index.cshtml` (with partials `_Results`, `_Pager`, `_ClassBadge`, `_Alerts`) | `SearchController.Index` (GET) | `ISearchService` or `ISmartSearchService` (when "Smart search" is ticked), `IReviewService.ListAsync` (review drop-down) | `SearchCriteria`, `SearchPageViewModel`, `SearchResult`, `NoticeListItem`; entity `Notice` |
| `Views/Notices/Index.cshtml` | `NoticesController.Index` (GET) | `ISearchService`, `IReviewService.ListAsync` | `SearchPageViewModel`, `SearchResult`, `NoticeListItem` |
| `Views/Notices/Details.cshtml` | `NoticesController.Details` (GET) | `INoticeService` (which calls `ISmartSearchService.GetRelatedAsync`) | `NoticeDetailsViewModel`, `RelatedNotice`, `ReviewOption`; entities `Notice`, `RiskReview` |
| (redirect to `Reviews/Details`) | `ReviewsController.AddNotices` (POST) | `IReviewService.AddNoticesAsync` | `AddNoticesInput`; entity `ReviewNotice` |
| `Views/Reviews/Index.cshtml` | `ReviewsController.Index` (GET) | `IReviewService.ListAsync` | `ReviewListItem`; entity `RiskReview` |
| `Views/Reviews/Create.cshtml`, `_Form.cshtml` | `ReviewsController.Create` (GET, POST) | `IReviewService.CreateAsync` | `ReviewInput`; entity `RiskReview` |
| `Views/Reviews/Edit.cshtml`, `_Form.cshtml` | `ReviewsController.Edit` (GET, POST) | `IReviewService.GetInputAsync`, `UpdateAsync` | `ReviewInput` |
| `Views/Reviews/Delete.cshtml` | `ReviewsController.Delete` (GET, POST) | `IReviewService.GetDetailsAsync`, `DeleteAsync` | `ReviewDetailsViewModel` |
| `Views/Reviews/Details.cshtml` (review workspace) | `ReviewsController.Details` (GET); `UpdateNotice`, `RemoveNotice`, `SaveFindings`, `SetStatus` (POST, redirect back) | `IReviewService` (all methods above) | `ReviewDetailsViewModel`, `ReviewNoticeItem`, `RelevanceSummary`, `ReviewNoticeInput`, `FindingsInput`; entities `RiskReview`, `ReviewNotice`, `Notice` |
| `Views/SavedSearch/Index.cshtml` | `SavedSearchController.Index` (GET); `Save`, `Delete` (POST); `Run` (GET, redirect to Search) | `ISavedSearchService` | `SavedSearchListItem`, `SaveSearchRequest`, `SavedSearchRun`, `SearchCriteria`; entity `SavedSearch` |
| `Views/Search/NotFound.cshtml` | any action when an id is missing or not the employee's | none (via `ControllerExtensions.NotFoundPage`) | message string |

## How the parts interact

1. **Start-up.** `ResearchModule.AddResearchModule` registers the services, the notice source and `NoticeSeeder`. `DatabaseInitialiser` runs the seeders by `Order`; `NoticeSeeder` (order 10) uses `NoticeImporter` and `ExcelNoticeSource` to load `FDAdataset.xlsx` if the table is empty, then adds the demo review.
2. **Search.** The query string is bound to `SearchCriteria` and validated (`DataAnnotations` plus `IValidatableObject`). The controller picks `SearchService` (SQL `LIKE` with parameters, filters and sort built by `NoticeQueryExtensions`) or `SmartSearchService`. The smart service gets the cached `NoticeIndex` from `NoticeIndexCache`, asks `SmartQueryParser` to turn the typed words into terms (typo fix against the vocabulary, synonyms from `SynonymDictionary`), applies the same database filters, scores notices in memory and pages the result. With an empty query it hands over to `SearchService`.
3. **Reviews.** Controllers call `IReviewService`. Each method takes the signed-in employee's id from `User.RequireUserId()` and only touches reviews with that `CreatedById`; anything else comes back as `OperationResult.NotFound()` and the controller shows the friendly 404 page. Rule violations come back as `Invalid` or `Duplicate` with a message that is shown as a validation error or an alert (`TempData`).
4. **Saved searches.** `SavedSearchService` turns `SearchCriteria` into JSON with `SearchCriteriaSerializer` for `SavedSearch.QueryJson`, and back (returning null for damaged JSON). `Run` redirects to the Search page using `SearchCriteria.ToRouteValues()`, so a saved search is just a stored URL.
5. **Cross-over with Member B.** The review workspace links to `/Share/Manage/{id}`, `/Feedback/Review/{id}` and `/Report/Review/{id}` by URL only; nothing in this design references B's classes.
