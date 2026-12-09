# Joint cross-role and security tests (run by hand on the merged app)

Run with `Auth:UseDevAuth` = `false` and a fresh database (delete `Hms.Web/hms.db`). Use two browsers or one normal and one private window. Accounts: `employee@andtr.test`, `customer1@acme-hospital.test`, `customer2@zenmed.test`, all with password `Passw0rd!`.

Most of these are also automated (`Hms.Tests/Integration`); running them by hand is separate evidence and also checks what automation cannot (layout, JavaScript prompts, the PDF in a viewer).

**Fill in "Actual result" and "Pass/Fail" yourself, keep failures, and note the fix.**

| Test No | Test (steps) | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|
| X01 | Open `/Reviews` while logged out | Redirected to the login page, then back to `/Reviews` after login as the employee | | |
| X02 | Log in as customer1, then open `/Search` | Access denied page (not the search page, no data) | | |
| X03 | As customer1 open `/Share/Manage/1` | Access denied page | | |
| X04 | As the employee open `/Portal` | Access denied page | | |
| X05 | Employee creates a review, adds 3 notices, shares it with customer1 only | Review status shows Shared; customer1 sees it in "Shared with me" | | |
| X06 | As customer2 open the shared review's `/Portal/Review/{id}` URL | "Not found" page (not "access denied", so its existence is not revealed) | | |
| X07 | As customer2 open `/Portal` | The shared review is not listed | | |
| X08 | As customer1 type the id of the employee's unshared draft review in `/Portal/Review/{id}` | "Not found" page | | |
| X09 | As customer1 add the comment `<script>alert(1)</script>` | Comment is displayed as visible text; no alert pops up | | |
| X10 | As customer1 add a comment of 2001 characters (paste) | Rejected with a message; nothing saved | | |
| X11 | As customer1 add an empty comment | Rejected with "Write a comment first." | | |
| X12 | As the employee open Feedback for that review | Customer1's comment is listed as unread, with the badge in the navbar | | |
| X13 | Employee replies | Reply saved; customer1 sees it on refresh | | |
| X14 | Employee exports the report, then the PDF | HTML report lists title, findings, notices with relevance and comments; the PDF opens in a viewer and is readable | | |
| X15 | Employee revokes customer1, then customer1 refreshes the review page | "Not found" page; the review has left customer1's list | | |
| X16 | Log in with a wrong password 5 times, then with the right password | Account is locked; correct password is refused for a few minutes | | |
| X17 | Log in using `/Account/Login?returnUrl=https://evil.test/` | After login you land on the home page of this site, never on evil.test | | |
| X18 | Register a new customer with the form, then try `/Reviews` | Registration works; the new user is a Customer and is denied `/Reviews` | | |
| X19 | While logged in, open the site in a second tab, log out in the first, then press a button in the second | Redirected to login, no data changed | | |
| X20 | Search `pacemakr` (typo) with smart search on | Results for pacemaker devices, with an explanation of the correction | | |
| X21 | Employee deletes a shared review | Warning is shown first; after deleting, customer1's list no longer shows it | | |
| X22 | Narrow the window to phone width and click through search, a review and the portal | Menus collapse; no content is cut off | | |
