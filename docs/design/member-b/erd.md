# Member B entity relationship diagram

This diagram covers the entities owned by the Access and Collaboration slice (identity, `Share`, `Comment`, `AuditLog`) and shows how they attach to Member A's `RiskReview` and `Notice`. The tables are created by the single baseline migration (`InitialCreate`); this slice adds no migrations.

```mermaid
erDiagram
    APPLICATION_USER ||--o{ USER_ROLE : "has"
    ROLE ||--o{ USER_ROLE : "granted by"
    APPLICATION_USER ||--o{ RISK_REVIEW : "creates (CreatedById)"
    RISK_REVIEW ||--o{ REVIEW_NOTICE : "contains"
    NOTICE ||--o{ REVIEW_NOTICE : "selected into"
    RISK_REVIEW ||--o{ SHARE : "is shared by"
    APPLICATION_USER ||--o{ SHARE : "receives (CustomerId)"
    APPLICATION_USER ||--o{ SHARE : "grants (SharedById)"
    RISK_REVIEW ||--o{ COMMENT : "discussed in"
    NOTICE |o--o{ COMMENT : "is about (optional)"
    APPLICATION_USER ||--o{ COMMENT : "writes (AuthorId)"

    APPLICATION_USER {
        string Id PK "ASP.NET Identity key, e.g. cust-0001"
        string UserName "same as Email"
        string Email "unique"
        string PasswordHash
        string DisplayName
        string Organisation
        datetimeoffset LockoutEnd "set after 5 failed logins"
        int AccessFailedCount
    }
    ROLE {
        string Id PK
        string Name "Employee or Customer"
    }
    USER_ROLE {
        string UserId PK, FK
        string RoleId PK, FK
    }
    RISK_REVIEW {
        int Id PK
        string Title
        string Status "Draft, Shared, Closed"
        string CreatedById FK "owner employee"
    }
    NOTICE {
        int Id PK
        string RecallNumber UK
    }
    REVIEW_NOTICE {
        int ReviewId PK, FK
        int NoticeId PK, FK
        string Relevance
        string EmployeeComment
    }
    SHARE {
        int Id PK
        int ReviewId FK
        string CustomerId FK
        string SharedById FK
        datetime SharedAt
        datetime RevokedAt "null while active"
    }
    COMMENT {
        int Id PK
        int ReviewId FK
        int NoticeId FK "nullable"
        string AuthorId FK
        string AuthorRole "Employee or Customer"
        string Text "1 to 2000 chars"
        datetime CreatedAt "UTC"
        bool IsRead "employee unread flag"
    }
    AUDIT_LOG {
        int Id PK
        string UserId "no FK"
        string Action
        int ReviewId "no FK, indexed"
        string Details "max 1000"
        datetime Timestamp "UTC"
    }
```

`AUDIT_LOG` has no relationship lines on purpose (see decision 3). In the code the Identity tables are `AspNetUsers`, `AspNetRoles` and `AspNetUserRoles`.

## Keys and constraints

| Entity | Primary key | Foreign keys and delete behaviour | Other constraints |
|---|---|---|---|
| ApplicationUser | `Id` (string) | n/a | Unique email (`RequireUniqueEmail`), password hash only (never the password) |
| Share | `Id` | `ReviewId` to RiskReview (cascade), `CustomerId` and `SharedById` to ApplicationUser (restrict) | Index on (`ReviewId`, `CustomerId`) for the access check |
| Comment | `Id` | `ReviewId` to RiskReview (cascade), `NoticeId` to Notice (set null), `AuthorId` to ApplicationUser (restrict) | `Text` required, max 2000; `AuthorRole` required, max 20; index on `ReviewId` |
| AuditLog | `Id` | none | `Action` required, max 60; `Details` max 1000; index on `ReviewId` |

## Design decisions

1. **`RevokedAt` instead of deleting a Share.** A revoke sets a timestamp. The row stays, so the employee can still see who had access and when, the audit trail stays consistent with the data, and re-sharing later simply adds a new row (the history of grants is kept). The access rule is one condition: a row for this review and this customer with `RevokedAt IS NULL`. The `IsActive` property on the model is ignored by EF and is only a convenience.
2. **Delete behaviour.** Deleting a review cascades to its shares and comments because they have no meaning without it. Users are `Restrict`ed: an account that wrote a comment or received a share cannot be hard-deleted by accident, which protects the record of the discussion. Deleting a notice only clears the optional `Comment.NoticeId` (set null), so the comment text survives.
3. **`AuditLog` has no foreign keys.** An audit trail must outlive the things it describes. If a review or user is deleted later, the log entry must not be deleted or blocked by a constraint. `ReviewId` is indexed so the audit page can filter by review, and names are looked up when the page is displayed (unknown ones show as "Unknown user" or no title).
4. **One `Share` row per grant, not a join table with a composite key.** A customer can be shared, revoked and shared again, so (`ReviewId`, `CustomerId`) is not unique. Uniqueness of the active grant is enforced in `ShareService` (serialised check-then-insert), not by the database, because the schema is frozen. All read paths use "any active row", so even a duplicate would not break access control.
5. **Role stored on the comment (`AuthorRole`).** The role is captured when the comment is written, so the thread still shows who spoke as a customer or as an employee even if accounts change later. The service sets it; it is never read from the request.
6. **Roles through Identity, not a column.** The `Role` is held in `AspNetUserRoles` and appears in the sign-in cookie as a role claim, so `[Authorize(Policy = ...)]` works without extra queries. Customers created by self-registration or by an employee are always put in the `Customer` role by `UserAdminService`.
7. **UTC everywhere.** All timestamps are stored in UTC and shown as "UTC" in the interface, so there is no ambiguity between users in different time zones.
8. **Unread tracking on the comment.** `IsRead` is only meaningful for customer comments (employees' own comments are created as read). The employee's unread count is a count of customer comments with `IsRead = false` on reviews they created.
