# Project Plan: Medical Device Safety & Recall Notice Platform

**Module:** MOD003263, Element 010-1 (70% of element mark). **Team:** 2 members (Member A, Member B). **Stack:** C# / ASP.NET Core MVC (.NET 10).
**Team deadline:** Fri 11 Dec 2026 (confirmed by the team; Canvas shows 16 Dec 14:00, so 11 Dec leaves a 5-day safety margin). **Plan started:** Fri 4 Dec.

Sources in `ref/`: `LiveBrief.pdf` (case study), the Canvas assessment page (task and rubric), `FDAdataset.xlsx` (data), `ReportTemplate2026.docx` (report template).

All four flags from the first plan are now settled:

| Flag | Decision |
|---|---|
| Team size | 2 members (Canvas assumes 5, so scope is the Must/Should/Could ladder in §6) |
| Time | Finish by **Fri 11 Dec** |
| Dataset | `ref/FDAdataset.xlsx`, copied into the app at `Hms.Web/Data/Seed/FDAdataset.xlsx` |
| Report template | `ref/ReportTemplate2026.docx` (sections in §2) |

---

## 1. What we are building

A web platform for **ANDtr** that helps employees with medical-device **risk analysis and review**.

| Actor | Can do |
|---|---|
| **Employee** | Search the recall dataset, review results, select relevant notices into a risk review, comment on them, store findings, share a review with customers, read and answer customer comments, generate a report |
| **Customer** | Open only the reviews shared with them (read-only), see the notices and the employee's comments, add their own comments |
| *Nice to have* | Smarter search (synonyms, typo tolerance, ranking) and a generated report |

Customers and employees have different permissions: a customer can never search the dataset, see unshared reviews, or edit anything except their own comments.

### The dataset (`FDAdataset.xlsx`)

About 616 FDA **medical device recall** records, one sheet, 13 columns. There are no separate "safety notices", only recalls, so a `Notice` is a recall record.

| Column | Meaning |
|---|---|
| PRODUCT CODE / Product Code Name / Regulation Number | FDA product classification |
| RECALL_NUMBER | Recall id such as `Z-0361-2016` (our unique key) |
| PRODUCT_DESCRIPTION, TRADE_NAME | What was recalled |
| RECALL_CLASS | 1, 2 or 3 (1 = most serious) |
| CENTER_CLASSIFICATION_DT, POSTED_INTERNET_DT, TERMINATION_DT | Dates; termination blank while the recall is ongoing |
| FEI_NUMBER, FIRM_NAME | The manufacturer / recalling firm |
| MANUFACTURER_RECALL_REASON | Why it was recalled |

The data is messy (line breaks inside cells, blank rows, text dates), so the importer is defensive and reports a summary.

## 2. What is assessed (Canvas rubric and `ReportTemplate2026.docx`)

Each member submits **two files**: an individual report (Word or PDF, **max 15 pages**, template) and the **ZIP of the application**. The ZIP is the same for both. Do not put source code in the report; use screenshots, diagrams, and GitHub references.

| Rubric criterion | Marks | Report section | What it asks for |
|---|---|---|---|
| Case study & requirements | 10 | 1 (1 page) | App description, **about 12 user stories (max 15) with 3–4 per member**, how they were prioritised, **your contribution** |
| Wireframes | 7 | 2.1 | Max 6 wireframes in total, your screens identified, design rationale |
| Database design | 6 | 2.2 | One ERD, the elements you designed |
| MVC class structure | 7 | 2.3 | One MVC diagram, your views, controllers, models, and how they interact |
| Software implementation | 20 | 3 (3 pages) | Per user story: view, controller, model, **GitHub commit/branch**, problems and solutions; real GitHub evidence |
| Testing | 15 | 4 (2 pages) | **At least 20 manual tests recorded, including failures**, with expected and actual results; unit tests optional but rewarded |
| Software maintenance plan | 5 | 5 (0.5 page) | Two-year maintenance needs, with one issue from your own code |
| My individual contribution | 10 | 6 (1 page) | Table: area, contribution, evidence |
| Individual reflection | 10 | 7 (1 page) | Specific evidence: challenges, a technical decision, what you learned from Agile |
| Progress reviews (weeks 4 and 8) | 5 + 5 | n/a | Likely already past; ask your tutor |

Every item is judged per person, so work is split into **vertical slices**: each member owns stories, wireframes, tables, controllers, tests and commits for their slice.

## 3. Technology and environment

| Concern | Choice |
|---|---|
| Framework | ASP.NET Core MVC, **.NET 10 (LTS)** (.NET 8 support ended Nov 2026) |
| Database | **SQLite** via EF Core 10 (one file, no server; created and seeded on first run) |
| Auth | ASP.NET Core Identity, roles `Employee` and `Customer`; **DevAuth** stub in Phase 1 |
| UI | Razor views, Bootstrap 5 |
| Import / report | ClosedXML (reads the `.xlsx`), QuestPDF Community (PDF) |
| Tests | xUnit, Moq, SQLite in-memory (`TestDb`), coverlet |

**Installed on this machine:** .NET SDK 10.0.404, `dotnet-ef` 10.0.15, report generator, VS Code C#/SQLite/Mermaid extensions. A teammate on another PC runs `tools\setup-dev.ps1`.

**NuGet gotcha:** newest EF Core / Identity packages (11.x) only support .NET 11. Add them with `--version "10.*"` (the csproj already does).

## 4. Phase structure

| Phase | What | Who | When |
|---|---|---|---|
| **Phase 0** | Shared scaffold on `main` (done) | joint | Fri 4 Dec |
| **Phase 1** | Each member builds and commits their slice **on their own branch**, using Agile sprints | A and B separately, no dependency | Fri 4 – Sun 6 Dec |
| **Phase 2** | Merge both branches, switch to real login, integration testing, reports (technical part built on `integration/phase-2`) | together | Mon 7 – Fri 11 Dec |

### How independence works

Both branches start from the same Phase 0 commit and each owns a **different set of files** (`docs/contract.md` §2 has the table). So the two branches merge without conflicts, and neither member needs the other's code to run their own branch.

- **Frozen baseline:** entities, `AppDbContext`, one baseline migration, `Program.cs`, layout, `Auth/`.
- **`DevAuth`:** an automatic login as a demo user, switchable from a navbar menu, so nobody waits for real login.
- **Own seed data:** A seeds the real notices; B seeds clearly-named `DEMO-` notices when none exist, so the customer side works alone.
- **Placeholder controllers:** every route already exists. Each member overwrites only their own.
- **Change protocol:** additive changes only, logged in `docs/contract-changes.md`.

## 5. Ownership split

| | **Member A: Research Workbench** (employee side) | **Member B: Access & Collaboration** |
|---|---|---|
| User stories led | US1 Search · US2 Filter, sort, save search · US3 Notice details · US4 Reviews · US5 Comments and findings · US6 Smart search | US7 Login and roles · US8 Share / revoke · US9 Customer portal · US10 Customer comments · US11 Feedback and replies · US12 Report |
| Controllers | `Notices`, `Search`, `Reviews`, `SavedSearch` | `Account`, `Users`, `Share`, `Portal`, `Feedback`, `Report` |
| Tables | `Notice`, `RiskReview`, `ReviewNotice`, `SavedSearch` | Identity users/roles, `Share`, `Comment`, `AuditLog` |
| Services | importer, search, smart search, review | share, access policy, comments, audit, report |

**Template note:** the report asks for 3–4 user stories per member. Each of you *leads* six stories in the product backlog, but in your report pick the 3–4 you contributed to most and describe those in depth.

**Scope ladder** (cut from the bottom if time slips): **Must** = US1, US3, US4, US5 (A) and US7, US8, US9, US10 (B). **Should** = filters, saved searches (A) and revoke, feedback, audit (B). **Could** = US6 smart search (A) and US12 report (B).

## 6. Phase 1 in detail (Agile sprints, parallel branches)

Backlog: `docs/agile/product-backlog.md`. Sprint plan: `docs/agile/sprint-plan.md`.

| Sprint | Member A | Member B |
|---|---|---|
| **1: foundations** | Dataset importer and seeder, keyword search (US1), notice list and details (US3) | Real login, roles, register, customer management (US7), first version of sharing (US8) |
| **2: core** | Filters, sort, paging, saved searches (US2), reviews with notices, ratings, comments, findings (US4, US5) | Customer portal (US9), customer comments (US10), revoke share |
| **3: extras and hardening** | Smart search (US6), validation, unit tests | Feedback and replies (US11), report and PDF (US12), audit log, access-control hardening, unit tests |

**What is already built for each branch (Phase 1 output):** the code, unit tests, a sprint log, wireframes, an ERD fragment, an MVC diagram, and a written manual test script (expected results only). They are in each worktree and listed in the hand-over notes.

### Your Phase 1 tasks (the human part, Fri 4 – Sun 6 Dec)

1. **Run your branch and read your code.** You must be able to explain every file you are submitting (see §9).
2. **Commit** your branch under your own GitHub account, in small commits that name the user story (suggested below).
3. **Run your manual tests** from `docs/testing/manual-tests-X.md` and fill in the *Actual result* and *Pass/Fail* columns honestly. Fix real failures on your branch and keep the failed run in the record (the rubric rewards investigated failures).
4. Turn your wireframes into proper figures (draw.io, Figma or Balsamiq) and render your ERD / MVC Mermaid diagrams.
5. Push your branch and open a draft pull request into `main`.

**Git hand-over steps (per member, in your own worktree):**

```powershell
# One-time: let each worktree have its own git identity (plain "git config" would be shared by all worktrees)
cd C:\Users\noman\Desktop\hms
git config extensions.worktreeConfig true

# Optional: put a real author on the scaffold commit (use the account of whoever pushes main), then re-point both branches
git config --worktree user.name "Name of main's pusher"; git config --worktree user.email "pusher@example.com"
git commit --amend --reset-author --no-edit

# Member A worktree: own identity, and re-point the branch (uncommitted files stay as they are)
cd ..\hms-member-a
git config --worktree user.name "Member A name"; git config --worktree user.email "a@example.com"
git reset --soft main

# Member B worktree
cd ..\hms-member-b
git config --worktree user.name "Member B name"; git config --worktree user.email "b@example.com"
git reset --soft main
```

Then commit story by story, for example (Member A):

```powershell
git add Hms.Web/Services/Research/Import* Hms.Web/Data/Seed/NoticeSeeder.cs
git commit -m "US1: import FDA recall dataset from Excel with a summary"
git add Hms.Web/Controllers/NoticesController.cs Hms.Web/Views/Notices
git commit -m "US3: notice list and details pages"
```

Make each commit when you really have reviewed and tested that piece. Do not backdate commits or fake timestamps: the history is evidence of your own work and markers read it.

## 7. Phase 2: merge and finish (Mon 7 – Fri 11 Dec)

### Status: the technical part of Phase 2 is built on branch `integration/phase-2`

Worktree: `C:\Users\noman\Desktop\hms-integration`. Details: `docs/phase2/integration-log.md`.

| Done (verified by running it) | Result |
|---|---|
| Both slices combined (trial `git merge` in a scratch clone) | 0 conflicts |
| `Auth:UseDevAuth` switched to `false`, real login for both roles | works |
| Automated end-to-end scenario and security tests (`Hms.Tests/Integration`) | 26 tests green; 224 tests in total |
| Code-quality gate (`dotnet format --verify-no-changes`, 0 warnings, no TODO / commented-out code / `Html.Raw`) | clean |
| Submission ZIP (`tools\make-submission.ps1`) dry-run from a clean extract | builds, tests pass, runs |
| Report-support documents: combined user stories, ERD, MVC, maintenance plan | `docs/report-support/` |

**Update 6 Dec:** the 17-step manual walkthrough has been run and passed; screenshots and ERD/MVC figures are in `docs/report-support/`.

**Not done, and cannot be done by an assistant:** committing under your accounts, running the manual tests by hand, checking the UI in a browser, drawing the final wireframe/ERD/MVC figures, writing your reports and reflections, and the AI-use declaration. Code coverage could not be measured with the available tools on .NET 10, so do not quote a percentage.

### Turning `integration/phase-2` into a real merge

The integration worktree holds an uncommitted combined copy, because neither feature branch has commits yet. After you have committed both feature branches (section 6):

```powershell
cd C:\Users\noman\Desktop\hms-integration
git config --worktree user.name "Name"; git config --worktree user.email "email"   # who authors the merge commits
powershell -ExecutionPolicy Bypass -File tools\phase2-merge.ps1
git status      # shows the Phase 2 files; review them, then:
git add -A; git commit -m "Phase 2: real login, integration tests, submission tooling and report support"
```

The script refuses to run unless both branches have commits, backs up the Phase 2 files, merges the two branches with `--no-ff`, copies the Phase 2 files back, then builds and tests. It was tested on a scratch clone.

### Remaining schedule (your work)

| Day | Tasks |
|---|---|
| **Fri 4 – Sun 6** | Commit both branches (section 6). Run and read your own code. Run your manual tests and record real results. |
| **Mon 7** | Run `tools\phase2-merge.ps1`, push `integration/phase-2`, open the pull request into `main`. Run the **cross-role tests** in `docs/testing/cross-role-tests.md` by hand. Decide the open items in `docs/integration-notes.md` (for example blocking deletion of a shared review). |
| **Tue 8** | Check every page in a real browser, desktop and phone width; fix defects, each in their own area. Take screenshots for the report. |
| **Wed 9** | Final manual-test pass for both members, final README check, run `tools\make-submission.ps1` and test the ZIP on a clean folder. |
| **Thu 10** | Write the individual reports (separately, from `docs/report-support/` and your own design docs). Submit if ready. |
| **Fri 11** | **Deadline.** Buffer only. |

**End-to-end scenario (must pass):**

1. Employee logs in and searches for a device (try a typo and a synonym).
2. Employee creates a review and adds three notices; rates them and comments.
3. Employee writes findings and shares the review with Customer 1.
4. Customer 1 logs in and sees only that review; adds a comment.
5. Customer 2 cannot open the review, even by typing its URL.
6. Employee sees and answers the customer comment, then exports the report (HTML and PDF).
7. Employee revokes Customer 1; Customer 1 can no longer open it.

## 8. Testing plan

- **Unit tests (xUnit):** each member's slice has 25+ tests in `Hms.Tests/Research` or `Hms.Tests/Collab`; the baseline adds a few shared ones. `dotnet test` must be green before every merge.
- **Manual tests:** each member runs **at least 25** from their script (the template needs 20 minimum), records Actual and Pass/Fail, and **keeps the failures** with what caused them and how they were fixed.
- **Cross-role security tests (joint, Wed 9):** direct URL to another customer's review, customer on employee routes, anonymous access, script text in a comment, over-long input, open-redirect return URL.
- **Coverage:** could not be measured with the tools available on .NET 10 (see `docs/phase2/integration-log.md`); report the number of tests and what they cover instead of a percentage.

## 9. Academic integrity and AI use (read this)

The code, tests and design documents for Phase 1 were written with an AI assistant (Claude Code). Your module is assessed individually, and the report asks you to explain *your* contribution and reflect on *your* decisions.

- Check ARU's current rules on generative-AI use for assessed work, and your tutor's, **before submitting**. Declare the AI assistance in your report if the rules require it, and describe your contribution accurately (what you reviewed, tested, fixed, decided, and changed). Do not claim authorship of work you did not do.
- Be able to explain every class you submit, because a tutor can ask. Read and run your branch, change something small on purpose (a rule, a message, a filter), and write the reflection from your real experience.
- Never alter commit dates or author details to make the history look different from what happened.

## 10. Risks

| Risk | Mitigation |
|---|---|
| Short timeline (7 days left) | Phase 1 is done in parallel up front; Phase 2 is mostly merge and test. Cut Could items first. |
| You do not fully understand code you did not write | §9: read, run, modify, and test it on your branch before Phase 2. |
| Merge conflicts | Strict file ownership (`docs/contract.md` §2), separate DI modules and nav partials, no feature-branch migrations. |
| Auth swap breaks something | Both auth modes produce identical claims; test with `UseDevAuth=false` on Mon 7. |
| Marker cannot run the ZIP | README run steps, SQLite DB created on first run, SDK version stated, dry run from a clean folder on Wed 9. |
| One member falls behind | Nothing blocks on the other; the Must stories of either branch still ship. |
| Dataset oddities | Importer reports skipped and duplicate rows; covered by unit tests against the real file. |

## 11. Final submission checklist

- [ ] Report: template followed, ≤ 15 pages, DOCX or PDF (not zipped), no source code in it
- [ ] About 12 user stories listed; 3–4 explained as yours; prioritisation described
- [ ] Wireframes (≤ 6 total, yours marked), one ERD, one MVC diagram
- [ ] Implementation section: per story, view / controller / model / GitHub commit / problems / fixes
- [ ] Testing section: ≥ 20 manual tests with Expected, Actual, Pass/Fail (failures included); unit tests mentioned
- [ ] Maintenance plan (two years, including one issue in your own code)
- [ ] Individual contribution table and reflection
- [ ] AI-use declaration if required (§9)
- [ ] ZIP of the full application (no `bin/`, `obj/`, `hms.db`), README, builds and runs from a clean extract
- [ ] Submitted before **Fri 11 Dec** (Canvas closes Wed 16 Dec 14:00)
