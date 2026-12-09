# Combined design pack (shared facts for both individual reports)

The template says some evidence is common to the team: user stories, the ERD, the MVC diagram and the final application. This file is the **team's shared version**. Your report must still explain **your own** contribution to each part (see the per-member files in `docs/design/member-a/` and `member-b/`).

## 1. The application in one paragraph

A web platform for ANDtr. Employees search a dataset of 583 FDA medical device recall notices (imported from `FDAdataset.xlsx`), pick the relevant ones into a risk review, rate and comment on them, record findings and share the review with named customers. Customers log in to see only what was shared with them, read the notices and the employee's comments, and add comments of their own. Employees see and answer those comments and can produce a printable or PDF report. Built with ASP.NET Core MVC (.NET 10), EF Core and SQLite, and ASP.NET Core Identity.

## 2. User stories and prioritisation (12 stories)

Priority is MoSCoW. "Led by" is the member who designed and implemented it; the other member only tested links to it.

| ID | Story (short) | Priority | Led by | Why this priority |
|---|---|---|---|---|
| US1 | Search notices by keyword | Must | A | The core job of the system: finding relevant recalls |
| US2 | Filter, sort, page and save searches | Must / Should | A | Needed to cope with ~580 notices; saving a search is convenience |
| US3 | View a notice's full details | Must | A | You cannot judge relevance without the detail |
| US4 | Create a risk review and select notices | Must | A | Required by the brief: "review and organise relevant notices" |
| US5 | Comment on notices and record findings | Must | A | Required by the brief: "add comments" and "store findings" |
| US6 | Smarter search (synonyms, typos, ranking) | Could | A | Named as "nice to have" in the brief |
| US7 | Log in; role-based access | Must | B | Two user types with different permissions is a brief requirement |
| US8 | Share a review with customers; revoke | Must / Should | B | Sharing is required; revoking is a safety feature |
| US9 | Customer views shared findings | Must | B | Required by the brief |
| US10 | Customer adds comments | Must | B | Required by the brief |
| US11 | Employee reads and replies to customer comments | Should | B | Completes the conversation but the Must stories work without it |
| US12 | Report of a risk review (HTML / PDF) | Could | B | Named as "nice to have" in the brief |

How the stories were prioritised: first by the brief (anything it says "should" is a Must, "may" is a Could), then by dependency (nothing is usable without search, reviews, login and sharing), then by effort for a two-person team in about a week.

## 3. Combined ERD

```mermaid
erDiagram
    ApplicationUser ||--o{ RiskReview : creates
    ApplicationUser ||--o{ Share : "receives (customer)"
    ApplicationUser ||--o{ Share : "grants (employee)"
    ApplicationUser ||--o{ Comment : writes
    ApplicationUser ||--o{ SavedSearch : owns
    RiskReview ||--o{ ReviewNotice : contains
    Notice ||--o{ ReviewNotice : "appears in"
    RiskReview ||--o{ Share : "shared via"
    RiskReview ||--o{ Comment : "discussed in"
    Notice |o--o{ Comment : "about (optional)"

    ApplicationUser {
        string Id PK
        string DisplayName
        string Organisation
        string Email
    }
    Notice {
        int Id PK
        string RecallNumber UK
        string ProductCode
        string ProductCodeName
        string RegulationNumber
        string ProductDescription
        string TradeName
        int RecallClass
        date ClassificationDate
        date PostedDate
        date TerminationDate
        string FeiNumber
        string FirmName
        string RecallReason
    }
    RiskReview {
        int Id PK
        string Title
        string Description
        string DeviceUnderReview
        string Findings
        int Status
        string CreatedById FK
        datetime CreatedAt
        datetime UpdatedAt
    }
    ReviewNotice {
        int ReviewId PK_FK
        int NoticeId PK_FK
        int Relevance
        string EmployeeComment
        datetime AddedAt
    }
    SavedSearch {
        int Id PK
        string OwnerId FK
        string Name
        string QueryJson
        datetime CreatedAt
    }
    Share {
        int Id PK
        int ReviewId FK
        string CustomerId FK
        string SharedById FK
        datetime SharedAt
        datetime RevokedAt
    }
    Comment {
        int Id PK
        int ReviewId FK
        int NoticeId FK
        string AuthorId FK
        string AuthorRole
        string Text
        datetime CreatedAt
        bool IsRead
    }
    AuditLog {
        int Id PK
        string UserId
        string Action
        int ReviewId
        string Details
        datetime Timestamp
    }
```

`AuditLog` has no foreign keys on purpose, so history survives deleting a review or user. Identity's own role and login tables are omitted for clarity. The Employee/Customer role is held in Identity's role tables.

Who designed which tables: **Member A** `Notice`, `RiskReview`, `ReviewNotice`, `SavedSearch`. **Member B** `ApplicationUser` and roles, `Share`, `Comment`, `AuditLog`. (The baseline was agreed jointly on day 0.)

## 4. Combined MVC structure

```mermaid
flowchart LR
    subgraph Views
        VR[Notices / Search / Reviews / SavedSearch views]
        VC[Account / Users / Share / Portal / Feedback / Report views]
    end
    subgraph Controllers
        CA[NoticesController<br/>SearchController<br/>ReviewsController<br/>SavedSearchController]
        CB[AccountController<br/>UsersController<br/>ShareController<br/>PortalController<br/>FeedbackController<br/>ReportController]
    end
    subgraph Services
        SA[NoticeService, SearchService, SmartSearchService<br/>ReviewService, SavedSearchService<br/>NoticeImporter + ExcelNoticeSource]
        SB[AccessPolicy, ShareService, CommentService<br/>PortalService, FeedbackService<br/>ReportService + ReportPdfRenderer<br/>UserAdminService, AuditService]
    end
    subgraph Models
        M[(AppDbContext, SQLite)]
        E[Notice, RiskReview, ReviewNotice, SavedSearch<br/>Share, Comment, AuditLog, ApplicationUser]
    end
    VR --> CA --> SA --> M
    VC --> CB --> SB --> M
    M --- E
    CA -. "plain links only" .-> CB
```

The two halves meet only in the database (shared entities) and in three plain URLs from a review page: `/Share/Manage/{id}`, `/Feedback/Review/{id}`, `/Report/Review/{id}`. Neither half calls the other's classes. Detailed per-member class diagrams are in `docs/design/member-a/mvc.md` and `docs/design/member-b/mvc.md`.

## 5. Layers and cross-cutting rules (good material for the design discussion)

- Thin controllers; business rules in services behind interfaces (easy to unit test with SQLite in memory).
- One central access rule (`AccessPolicy.CanCustomerView`) for every customer read; unshared reviews return 404 so their existence is not revealed.
- Anti-forgery token on every POST; Razor output encoding (no `Html.Raw` on user text); security headers; lockout after five failed logins; open-redirect protection on login.
- Input is validated server-side with data annotations and service-level rules.
