# Medical Device Safety and Recall Notice Platform

ASP.NET Core MVC (.NET 10) web application for ANDtr. Employees search a dataset of FDA medical device recall notices, build risk reviews, comment on notices and share findings with customers. Customers see and comment on only the findings shared with them.

Module MOD003263, Element 010-1. See `PROJECT_PLAN.md` for the plan and `docs/contract.md` for how the two team members worked in parallel.

## Requirements

- Windows, macOS or Linux
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (on Windows you can run `tools\setup-dev.ps1`)
- No database server is needed: the app uses SQLite and creates `Hms.Web/hms.db` on first run, then imports the 616-row FDA dataset (583 unique notices) and creates the demo accounts.

## Run

```
dotnet run --project Hms.Web
```

Open http://localhost:5261 and log in.

## Demo accounts (password `Passw0rd!` for all)

| Account | Role | Can do |
|---|---|---|
| employee@andtr.test | Employee | Search, build reviews, share, answer comments, report, manage customers |
| customer1@acme-hospital.test | Customer | Sees the demo review shared with them, can comment |
| customer2@zenmed.test | Customer | Sees nothing until a review is shared with them |

Customers can also register themselves on the Register page (always a Customer).

`Auth:UseDevAuth` in `Hms.Web/appsettings.json` is `false`, so real login is used. Setting it to `true` signs you in automatically and adds a "Dev user" menu for switching accounts (useful for demos).

## Suggested demo path

1. Log in as the employee, search `tracheal`, open a notice, create a review and add notices.
2. Rate and comment on notices, write findings, then use **Share** to give customer1 access.
3. Log in as customer1 (private window): open the review under "Shared with me" and add a comment.
4. Back as the employee: open **Feedback**, reply, then open the **Report** and the PDF.
5. Try smart search with a typo: `pacemakr`.

## Test

```
dotnet test
```

224 tests: unit tests for both members' areas, and `Hms.Tests/Integration` which starts the whole app with real login and runs the end-to-end scenario and the security checks.

## Project layout

```
Hms.Web/    ASP.NET Core MVC app (Controllers, Models, Views, Data, Services, Auth)
Hms.Tests/  xUnit tests (Research = Member A, Collab = Member B, Integration = both)
docs/       contract, agile records, design, test scripts, report support
tools/      setup-dev.ps1, make-submission.ps1
```

## Reset the database

Stop the app and delete `Hms.Web/hms.db`. It is recreated on the next run.
