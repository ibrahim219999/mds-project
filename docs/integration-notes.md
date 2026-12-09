# Integration notes

Things one member stubbed locally or assumed, and how each was resolved in Phase 2 (branch `integration/phase-2`).

| From | Item | Resolution |
|---|---|---|
| A | Links to B's pages (`/Share/Manage`, `/Feedback/Review`, `/Report/Review`) were placeholders on A's branch | Work after the merge; covered by the end-to-end test |
| A | Controllers depend on the `EmployeeOnly` policy registered by B's `CollabModule`; only tested under DevAuth | Verified with real login in `SecurityIntegrationTests` and `EndToEndScenarioTests` |
| A | `Shared` status is never set or downgraded by A | Confirmed: B's `ShareService` is the only code that moves a review in or out of `Shared`; `Closed` is never touched |
| A | Deleting a shared review cascades to shares and comments | **Open**: left as is; A shows a warning. Team decision needed (see `docs/phase2/integration-log.md`) |
| B | `Auth:UseDevAuth` must be switched to false | Done in `appsettings.json` |
| B | Old `hms.db` with `DEMO-` notices would stop A's real import | Seeder order (A=10 then B=20) means the merged app imports the real dataset first and B reuses real notices. **Delete any old local `Hms.Web/hms.db`** before the first merged run |
| B | `CollabDevAuthHandler` is only registered while DevAuth is on | Left in place; harmless, and useful if DevAuth is switched back on for demos |
| B | No `TempData` rendering in `_Layout`; each Collab page renders its own flash partial | Left as is (works) |
| B | Replies are not addressed to a single customer; audit page is per-employee; no unique index for active shares | Documented as limitations |
