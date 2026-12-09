# ERD: Member A entities

Entities owned by Member A: `Notice`, `RiskReview`, `ReviewNotice`, `SavedSearch`. Foreign keys to the Identity user table (`ApplicationUser`) are shown; B's entities (`Share`, `Comment`, `AuditLog`) are left out except where they attach to A's tables (see "Delete behaviour").

```mermaid
erDiagram
    ApplicationUser ||--o{ RiskReview : "creates (CreatedById)"
    ApplicationUser ||--o{ SavedSearch : "owns (OwnerId)"
    RiskReview ||--o{ ReviewNotice : "contains"
    Notice ||--o{ ReviewNotice : "selected in"

    ApplicationUser {
        string Id PK
        string DisplayName
        string Organisation
    }
    Notice {
        int Id PK
        string RecallNumber UK "max 40, unique"
        string ProductCode "max 20, indexed"
        string ProductCodeName "max 300"
        string RegulationNumber "max 40"
        string ProductDescription
        string TradeName "max 500"
        int RecallClass "1=I, 2=II, 3=III, indexed"
        datetime ClassificationDate
        datetime PostedDate "nullable, indexed"
        datetime TerminationDate "nullable"
        string FeiNumber "max 40"
        string FirmName "max 300, indexed"
        string RecallReason
    }
    RiskReview {
        int Id PK
        string Title "required, max 200"
        string Description "max 4000"
        string DeviceUnderReview "max 200"
        string Findings "max 8000"
        int Status "0=Draft, 1=Shared, 2=Closed"
        string CreatedById FK "indexed"
        datetime CreatedAt
        datetime UpdatedAt
    }
    ReviewNotice {
        int ReviewId PK, FK
        int NoticeId PK, FK
        int Relevance "0=NotRated, 1=Low, 2=Medium, 3=High"
        string EmployeeComment "max 4000"
        datetime AddedAt
    }
    SavedSearch {
        int Id PK
        string OwnerId FK
        string Name "required, max 100"
        string QueryJson "required"
        datetime CreatedAt
    }
```

## Design decisions

- **Notice mirrors the dataset.** One row per FDA recall notice. The file has no separate "safety notice" type, so there is one table. `RecallNumber` is unique because the file repeats some recalls (33 repeated rows in the supplied file); the importer skips repeats, and the database index is the safety net.
- **Composite key on `ReviewNotice` (`ReviewId` + `NoticeId`).** A notice can be in a review only once, and the key enforces that in the database as well as in `ReviewService` (a concurrent double click gives a `DbUpdateException` that is turned into a friendly message). The join table also carries data about the relationship (relevance rating, employee comment, when it was added), which is why it is an entity and not a hidden many-to-many.
- **Indexes** match the search screen: `RecallClass`, `ProductCode`, `FirmName` and `PostedDate` are the filter and sort columns; `RecallNumber` is unique; `RiskReview.CreatedById` speeds up "my reviews". Keyword search uses `LIKE` and cannot use an index, which is acceptable for about 600 rows.
- **Nullable dates.** `TerminationDate` is null while a recall is ongoing, so "ongoing vs terminated" is a null check. `PostedDate` is also null in the source for some rows, so date sorting falls back to `ClassificationDate`.
- **Enums stored as integers** (`RecallClass`, `RelevanceRating`, `ReviewStatus`), so sorting by class is a plain numeric sort (class I first).
- **`SavedSearch.QueryJson`.** The criteria are stored as JSON instead of one column per filter, so a new filter needs no schema change. The JSON is validated when it is read back, because stored data is not trusted.
- **Ownership.** `RiskReview.CreatedById` and `SavedSearch.OwnerId` are the foreign keys to `ApplicationUser`. Every service query filters on them, so an employee cannot reach another employee's data by changing an id.
- **Delete behaviour.**
  - Deleting a `RiskReview` cascades to its `ReviewNotice` rows (and, through B's configuration, its `Share` and `Comment` rows); the `Notice` rows stay.
  - Deleting a `Notice` cascades to `ReviewNotice` rows (the app never deletes notices).
  - `RiskReview.CreatedBy` is `Restrict`: a user who owns reviews cannot be deleted.
  - Deleting a user cascades to their `SavedSearch` rows.
- **`UpdatedAt`** is set by `ReviewService` on every change to a review or its notices, so the list can show the most recently touched review first.
