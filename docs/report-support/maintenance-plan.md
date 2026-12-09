# Software maintenance plan: draft for report section 5

The template asks (max half a page) for the maintenance needed if the system continued for two years, including **at least one issue related to functionality you personally developed**. This draft is shared; keep the shared items short and put your own issue in your own words.

| Type | What | When | Why |
|---|---|---|---|
| **Corrective** | Fix defects found in use; keep the manual test script and the automated end-to-end tests as the regression suite | Continuous, review monthly | Failures in search, sharing or comments directly affect risk decisions |
| **Adaptive** | Upgrade .NET (10 is supported until Nov 2028), EF Core, Identity and QuestPDF each year; move SQLite to SQL Server or PostgreSQL if several users work at once | Plan an upgrade every 12 months; DB move at the first sign of lock contention | Platform support ends; SQLite allows one writer at a time |
| **Adaptive** | Replace the one-off Excel import with a scheduled import from the FDA recall data feed so notices stay current | Year 1 | The dataset is a snapshot; recalls are published continually |
| **Perfective** | Real full-text search (SQLite FTS5 or a search engine), email notification when a customer comments or a review is shared, richer report formats | Year 1-2 | Users will want faster and smarter search and fewer manual checks |
| **Preventive** | Dependency and security scanning, backups of the database, log monitoring, periodic review of the audit log, penetration test before wider customer rollout | Quarterly | The system holds customer-facing risk findings |

## Issues in individual areas (examples to adapt)

- **Member A (search):** the smart-search index is rebuilt in memory from all notices. With a live feed of tens of thousands of notices this must move to a database full-text index, and the synonym dictionary needs a medical-device expert to review it twice a year.
- **Member B (sharing and comments):** a reply is currently visible to every customer who has access to a review, and customers cannot be notified. A two-year plan would add per-customer threads, notifications and data-retention rules for old shares and comments.

## Ownership and cost

One part-time developer (about 2 days a month) covers corrective and preventive work; a yearly upgrade sprint of about 5 days covers adaptive work.
