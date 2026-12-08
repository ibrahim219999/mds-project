# Member B MVC design

## Class diagram

```mermaid
classDiagram
    direction LR

    class AccountController {
        +Login(returnUrl)
        +Login(LoginViewModel)
        +Logout()
        +Register()
        +Register(RegisterViewModel)
        +AccessDenied()
    }
    class UsersController {
        +Index()
        +Create()
        +Create(RegisterViewModel)
        +Audit(reviewId, page)
    }
    class ShareController {
        +Manage(reviewId)
        +Add(reviewId, customerId)
        +Revoke(reviewId, shareId)
    }
    class PortalController {
        +Index()
        +Review(id)
        +AddComment(id, CommentInputModel)
    }
    class FeedbackController {
        +Index()
        +Review(reviewId)
        +Reply(reviewId, CommentInputModel)
        +MarkRead(reviewId, commentId)
    }
    class ReportController {
        +Review(reviewId)
        +Pdf(reviewId)
    }

    class IAccessPolicy {
        <<interface>>
        +CanCustomerViewAsync(reviewId, customerId)
        +IsReviewOwnerAsync(reviewId, employeeId)
    }
    class IShareService {
        <<interface>>
        +ShareAsync(reviewId, customerId, sharedById)
        +RevokeAsync(reviewId, shareId, revokedById)
        +GetManageModelAsync(reviewId, employeeId)
    }
    class ICommentService {
        <<interface>>
        +AddCustomerCommentAsync(...)
        +AddEmployeeReplyAsync(...)
        +CountUnreadAsync(employeeId)
        +MarkReadAsync(reviewId, employeeId, commentId)
    }
    class IPortalService {
        <<interface>>
        +ListAsync(customerId)
        +GetReviewAsync(reviewId, customerId)
    }
    class IFeedbackService {
        <<interface>>
        +GetOverviewAsync(employeeId)
        +GetReviewAsync(reviewId, employeeId)
    }
    class IReportService {
        <<interface>>
        +BuildAsync(reviewId, employeeId)
        +GeneratePdfAsync(reviewId, employeeId)
    }
    class IReportPdfRenderer {
        <<interface>>
        +Render(ReportViewModel)
    }
    class IAuditService {
        <<interface>>
        +Record(...)
        +LogAsync(...)
        +GetPageAsync(employeeId, reviewId, page)
    }
    class IUserAdminService {
        <<interface>>
        +CreateCustomerAsync(NewCustomerRequest, actorId)
        +ListCustomersAsync()
    }

    class AccessPolicy
    class ShareService
    class CommentService
    class PortalService
    class FeedbackService
    class ReportService
    class ReportPdfRenderer
    class AuditService
    class UserAdminService

    IAccessPolicy <|.. AccessPolicy
    IShareService <|.. ShareService
    ICommentService <|.. CommentService
    IPortalService <|.. PortalService
    IFeedbackService <|.. FeedbackService
    IReportService <|.. ReportService
    IReportPdfRenderer <|.. ReportPdfRenderer
    IAuditService <|.. AuditService
    IUserAdminService <|.. UserAdminService

    AccountController --> IUserAdminService
    UsersController --> IUserAdminService
    UsersController --> IAuditService
    ShareController --> IShareService
    PortalController --> IPortalService
    PortalController --> ICommentService
    FeedbackController --> IFeedbackService
    FeedbackController --> ICommentService
    ReportController --> IReportService

    CommentService --> IAccessPolicy
    PortalService --> IAccessPolicy
    ShareService --> IAuditService
    CommentService --> IAuditService
    PortalService --> IAuditService
    ReportService --> IAuditService
    ReportService --> IReportPdfRenderer
    UserAdminService --> IAuditService

    class AppDbContext
    class Share
    class Comment
    class AuditLog
    class RiskReview
    class Notice
    class ReviewNotice
    class ApplicationUser

    ShareService ..> AppDbContext
    CommentService ..> AppDbContext
    PortalService ..> AppDbContext
    AppDbContext o-- Share
    AppDbContext o-- Comment
    AppDbContext o-- AuditLog
    AppDbContext o-- RiskReview
    AppDbContext o-- Notice
    AppDbContext o-- ReviewNotice
    AppDbContext o-- ApplicationUser

    class LoginViewModel
    class RegisterViewModel
    class ShareManageViewModel
    class PortalReviewViewModel
    class CommentInputModel
    class FeedbackReviewViewModel
    class ReportViewModel
    class AuditPageViewModel

    AccountController ..> LoginViewModel
    AccountController ..> RegisterViewModel
    UsersController ..> AuditPageViewModel
    ShareController ..> ShareManageViewModel
    PortalController ..> PortalReviewViewModel
    PortalController ..> CommentInputModel
    FeedbackController ..> FeedbackReviewViewModel
    ReportController ..> ReportViewModel
```

`SignInManager<ApplicationUser>` (ASP.NET Core Identity) is injected into `AccountController` for login and logout; it is not drawn to keep the diagram readable.

## Views, actions, services and models

| View | Controller action | Services used | Models / view models |
|---|---|---|---|
| `Account/Login` | `AccountController.Login` (GET, POST) | `SignInManager` | `LoginViewModel` |
| `Account/Register` | `AccountController.Register` (GET, POST) | `IUserAdminService` (`UserManager`, `IAuditService`) | `RegisterViewModel`, `ApplicationUser` |
| `Account/AccessDenied` | `AccountController.AccessDenied` | none | none |
| `Users/Index` | `UsersController.Index` | `IUserAdminService` | `CustomerListItem`, `ApplicationUser`, `Share` |
| `Users/Create` | `UsersController.Create` (GET, POST) | `IUserAdminService` | `RegisterViewModel` |
| `Users/Audit` | `UsersController.Audit` | `IAuditService` | `AuditPageViewModel`, `AuditRow`, `AuditLog`, `RiskReview` |
| `Share/Manage` | `ShareController.Manage`, `Add`, `Revoke` | `IShareService`, `IAuditService` | `ShareManageViewModel`, `Share`, `RiskReview`, `ApplicationUser` |
| `Portal/Index` | `PortalController.Index` | `IPortalService` | `PortalIndexItem`, `Share`, `RiskReview` |
| `Portal/Review` | `PortalController.Review`, `AddComment` | `IPortalService`, `ICommentService`, `IAccessPolicy`, `IAuditService` | `PortalReviewViewModel`, `PortalNoticeItem`, `CommentItem`, `CommentInputModel`, `Notice`, `ReviewNotice`, `Comment` |
| `Portal/_CommentThread` (partial, also used by Feedback) | n/a | n/a | `CommentItem` |
| `Portal/NotFound` | used by every Collab controller for 404 | none | none |
| `Feedback/Index` | `FeedbackController.Index` | `IFeedbackService` | `FeedbackIndexItem` |
| `Feedback/Review` | `FeedbackController.Review`, `Reply`, `MarkRead` | `IFeedbackService`, `ICommentService` | `FeedbackReviewViewModel`, `CommentItem`, `CommentInputModel`, `Comment` |
| `Report/Review` | `ReportController.Review`, `Pdf` | `IReportService`, `IReportPdfRenderer`, `IAuditService` | `ReportViewModel`, `ReportNoticeRow`, `RiskReview`, `ReviewNotice`, `Notice` |
| `Shared/_NavCollab` (partial) | none (rendered on every page) | `ICommentService.CountUnreadAsync` | none |

### How the pieces interact

1. The browser requests a URL. Routing picks a Collab controller. `[Authorize(Policy = ...)]` runs first: anonymous users are redirected to the login page, and a signed-in user with the wrong role is redirected to the access denied page.
2. The controller does as little as possible: it reads the signed-in user's id from the claims, validates `ModelState`, calls one service method and chooses the result (a view, a redirect with a flash message, or a 404 page).
3. The service holds the business rule (who may see or change what, validation, status changes) and talks to the database through `AppDbContext`. Services that change data also call `IAuditService.Record`, which adds the audit row to the same `SaveChanges`, so the action and its audit entry are saved together or not at all.
4. The service returns a view model (a plain class made for the page), so Razor views never touch EF entities directly and never see data the user may not have.
5. `Program.cs` is untouched: `CollabModule.AddCollabModule` registers Identity, the two policies, DevAuth, every service and the seeder.

## Security design

- **One access rule.** `IAccessPolicy.CanCustomerViewAsync(reviewId, customerId)` is true only when this exact customer has a `Share` row for the review with `RevokedAt = null`. `PortalService` and `CommentService` both call it, and no customer-facing query reads review data without it. Revoking a share therefore takes effect on the very next request.
- **404, not 403, for what you may not see.** A customer asking for another customer's review, an unshared review, a revoked share or an id that does not exist all get the same 404 page, so the response never reveals whether a review exists. A wrong role (for example a customer opening an employee page) is redirected to the access denied page instead, because the page itself is not secret.
- **Ownership for employees.** Sharing, revoking, feedback, reply, mark as read, reports and the audit page are limited to reviews where `RiskReview.CreatedById` is the signed-in employee (`IsReviewOwnerAsync`, or the same filter inside the query). Another employee's review id also returns 404. The rule lives in the services, so it still holds if a controller is changed.
- **Customers cannot see each other.** The portal returns only the customer's own comments and the employee's comments. A customer cannot comment on a notice that is not in the review (checked in `CommentService`).
- **Antiforgery.** Every POST action has `[ValidateAntiForgeryToken]` and every form is rendered by the form tag helper, which adds the token. A POST without a token returns 400.
- **Output encoding.** User text (comments, names, organisations, findings) is only ever written with Razor's `@` expression, which HTML-encodes it. There is no `Html.Raw`. `<script>` in a comment is displayed as text. Comments are shown with `white-space: pre-wrap` so line breaks survive without allowing markup.
- **Input validation.** DataAnnotations on the view models for the first check, and the service checks again (trim, 1 to 2000 characters, notice membership), so a caller that bypasses model binding is still safe. Over-posting is not possible: the registration form has no role field and the service always assigns `Customer`.
- **Authentication hardening.** Passwords are hashed by Identity and must meet the password rules. Five failed logins lock the account for five minutes. The login error does not say whether the email exists. The return URL is only followed when `Url.IsLocalUrl` is true (no open redirect). The cookie is HttpOnly, SameSite Lax and expires after eight hours of inactivity.
- **Other headers.** Portal responses are `no-store`. `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY` and `Referrer-Policy: same-origin` are added by a startup filter registered in `CollabModule`.
- **Audit trail.** Shares, revokes, views of a shared review, comments, replies, report PDFs and account creation are logged with user, review and UTC time.
