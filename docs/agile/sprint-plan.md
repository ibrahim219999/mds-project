# Agile way of working

We use a light Scrum approach with two members, one product backlog (`product-backlog.md`) and three short sprints per member in Phase 1. Each member works on their own branch, so the two sprint streams run in parallel and never block each other.

| Sprint | Goal | Member A (Research Workbench) | Member B (Access and Collaboration) |
|---|---|---|---|
| **Sprint 1: foundations** | A walking skeleton of the main flow, demoable | US1 (search), US3 (notice details), dataset import | US7 (login and roles), US8 first version (share a review) |
| **Sprint 2: core stories** | Every Must story works end to end | US2 (filter, sort, paging, saved searches), US4 (reviews), US5 (comments and findings) | US9 (customer portal), US10 (customer comments), revoke share |
| **Sprint 3: extras and hardening** | Should/Could stories, tests, polish | US6 (smart search), validation, error handling, unit tests | US11 (feedback and replies), US12 (report), audit log, access-control hardening, unit tests |

## Ceremonies (kept small)

- **Sprint planning:** pick the stories above, split into tasks. The task list is written at the top of each sprint log.
- **Daily check-in (15 minutes):** what I did, what I will do, any blockers. No task depends on the other member, so there should be none.
- **Sprint review:** demo the story to the other member using the demo accounts.
- **Retrospective:** one line each in the sprint log: what went well, what to change.

## Definition of done

1. The acceptance criteria in the backlog are met and demoed with the demo accounts.
2. Inputs validated, errors handled, no unhandled exception page.
3. Unit tests written for the business rules and passing; manual tests written in `docs/testing/`.
4. `dotnet format` run; no commented-out code; short comments on each class and method group.
5. Committed to the member's own branch with a message that names the user story, for example `US4: add notices to a risk review`.

## Per-member records (created in Phase 1)

| File | Content |
|---|---|
| `docs/agile/sprint-log-a.md` / `sprint-log-b.md` | Sprint-by-sprint task list, what was built, files touched, retrospective notes |
| `docs/design/member-a/` / `member-b/` | Wireframes, ERD fragment, MVC class diagram for that member's screens, for the report |
| `docs/testing/manual-tests-a.md` / `manual-tests-b.md` | Manual test scripts (expected results filled in; **actual results and pass/fail are filled in by the member when they run the test**) |
