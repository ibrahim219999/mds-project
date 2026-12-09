# Manual test script: Member A (Research Workbench)

**Tester:** ____________  **Date:** ____________  **Build/branch:** `feature/member-a-research`

## Set-up

1. Delete `Hms.Web/hms.db*` so the database starts fresh, then run `dotnet run --project Hms.Web` and open the printed URL.
2. The app signs you in as the demo employee (DevAuth). The navbar "Dev user" drop-down switches to `customer1` or `customer2`.
3. On first start the dataset is imported: 616 rows read, 583 imported, 33 duplicate recall numbers skipped. One demo review "Demo: tracheal tube cuff recalls" exists.
4. Fill in **Actual result** and **Pass/Fail** yourself while running each test. They are left blank on purpose.

Unless a test says otherwise, you are signed in as the employee. "Review page" means `/Reviews/Details/{id}`.

## US1 and US3: search and notice details

| Test No | Test (description and steps) | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|
| A-01 | Open `/Notices`. | The first page lists 20 notices, newest first, with the heading "All recall notices" and a pager. The text "Showing 1-20 (page 1 of 30)" and "583 notices found" is shown. | | |
| A-02 | Open `/Search` with no keyword and click Search. | All 583 notices are listed (an empty search lists everything), 20 per page, with the count. | | |
| A-03 | Search for `tracheal tube`. | "94 notices found." Every row shows tracheal or tube in its trade name, description, product code name or reason. | | |
| A-04 | Search for `TRACHEAL TUBE` in capitals, then `tracheal   tube` with extra spaces. | The same 94 notices as A-03 (case does not matter, extra spaces are ignored). | | |
| A-05 | Search for `tracheal Stryker` (two words from different fields). | Only notices that match both words are listed (words are combined with AND); the count is lower than for `tracheal` alone. | | |
| A-06 | Search for `Z-0361-2016` (a recall number). | The notice with that recall number is listed. | | |
| A-07 | Search for `zzzzqqq`. | "0 notices found." and a friendly box "Nothing matched your search" with buttons "Show all notices" and "Try smart search". No error page. | | |
| A-08 | Search for a very long keyword: paste 250 letters `a` into the Keywords box (the box stops at 200) or use the URL `/Search?q=` followed by 250 `a` characters. | No crash. Either the box limits the text to 200 characters, or the page shows "The field Keywords must be a string with a maximum length of 200." and no results. | | |
| A-09 | Search for `%` and then `_` and then `'; DROP TABLE Notices; --`. | Each shows "0 notices found." (the characters are matched literally). Afterwards `/Notices` still lists all 583 notices. | | |
| A-10 | Search for `<script>alert(1)</script>`. | No alert pops up. The Keywords box shows the text as typed and "0 notices found." appears. | | |
| A-11 | Click a notice's trade name in the results to open its details page. | The page shows the recall number, trade name, firm with FEI number, product code and name, regulation number, classification/posted/termination dates written in words (for example "2 December 2015"), the reason and the full description with its line breaks. | | |
| A-12 | On a details page, read the grey box under the title. | It names the class (for example "Class II (moderate)") and explains it in plain English. A Class I notice says "most serious" and mentions serious harm or death. | | |
| A-13 | Open `/Notices/Details/99999` and `/Notices/Details/abc`. | The first shows a "Not found" page ("That notice does not exist.") with HTTP 404. The second is a 404. | | |
| A-14 | Open a notice whose termination date is blank, then one that has a termination date. | The first shows "Not terminated (recall is ongoing)" and an Ongoing badge; the second shows the termination date and a Terminated badge. | | |

## US2: filters, sorting, paging, saved searches

| Test No | Test (description and steps) | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|
| A-15 | On `/Search` open "Filters and sorting", choose Recall class "Class I", and Search. | Only Class I notices are listed; every row shows a red "Class I" badge; the filter stays selected after the search. | | |
| A-16 | Filter by Product code `BSK` and Recall status "Ongoing only". | Only notices with product code BSK and no termination date are listed (rows show the Ongoing badge). | | |
| A-17 | Enter Posted from `2016-01-01` and Posted to `2016-12-31`. | Only notices posted in 2016 (both end dates included) are listed. | | |
| A-18 | Enter Posted from `2022-01-01` and Posted to `2021-01-01` (from after to). | The page shows "The 'posted from' date must not be after the 'posted to' date." and no results. | | |
| A-19 | Change Sort by to each option in turn: newest, oldest, class most serious first, firm A to Z. | Newest/oldest order by posted date (newest first or oldest first); "Class" lists Class I rows first; "Firm" lists firms alphabetically. | | |
| A-20 | Search for `tube` with sort "Firm A to Z", go to page 2 using the pager. | Page 2 loads, the Keywords and sort are unchanged, and the page indicator shows page 2. The URL still contains `q=tube` and `sort=Firm`. | | |
| A-21 | Open `/Search?page=0`, then `/Search?page=999`. | Page 0 shows page 1; page 999 shows the last page (page 30 of 30, "Showing 581-583"). Neither gives an error. | | |
| A-22 | Open `/Search?page=abc` and `/Search?recallClass=9`. | A validation message is shown ("The value 'abc' is not valid for Page" / "The value '9' is invalid") and no error page appears. | | |
| A-23 | Search for `tracheal` with Class I selected, type the name `Class I tracheal` in "Save this search as" and click Save search. | You are taken to "My saved searches" with a green "Search ... saved" message and a row showing `Keywords: tracheal; Class I`. | | |
| A-24 | In My saved searches click Run on that row. | You are taken to `/Search?q=tracheal&recallClass=1` and the same results appear. | | |
| A-25 | Run any search (for example `tube`), leave the "Save this search as" box empty and click Save search. | The browser asks you to fill in the name field (the box is required). No search is saved. If you type a name of more than 100 characters the box stops at 100. | | |
| A-26 | In My saved searches click Delete on a row and confirm the dialog. | The row disappears and "Saved search deleted." is shown. Cancelling the dialog keeps the row. | | |
| A-27 | Switch to `customer1` in the Dev user drop-down and open `/Search`, `/Notices`, `/Reviews`, `/SavedSearch`. | Each is refused (access denied / HTTP 403). The navbar shows no Notices/Search/My reviews links for a customer. Switch back to the employee afterwards. | | |

## US4 and US5: reviews, comments and findings

| Test No | Test (description and steps) | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|
| A-28 | Open `/Reviews`. | The list shows "Demo: tracheal tube cuff recalls" with status Draft, 4 notices and 1 high-relevance notice, plus Open/Edit/Delete buttons. | | |
| A-29 | Click New review and press "Create review" with the Title empty. | The form stays open with "Please give the review a title." No review is created. | | |
| A-30 | Create a review with Title `Valve review`, Device `Heart valves`. | You land on the review page with a green message, the status Draft, "Selected notices (0)" and the empty-state text. It appears in `/Reviews`. | | |
| A-31 | Try a Title of 201 characters (the box stops at 200; or paste and submit). | Either the box limits the text, or the form shows an error about the maximum length. No review is created with a longer title. | | |
| A-32 | Search for `valve`, tick three notices, choose `Valve review` in the drop-down and click "Add selected to review". | You land on the review page: "Added 3 notices to the review." and "Selected notices (3)". | | |
| A-33 | Click "Add selected to review" without ticking anything. | A message "Please tick at least one notice first." appears (or, without JavaScript, the page returns with "Please select at least one notice."). Nothing is added. | | |
| A-34 | Open a details page of a notice already in `Valve review` and look at the "Risk reviews" box. | The box lists `Valve review` under "Already part of". The Add to review drop-down does not offer that review. | | |
| A-35 | Add the same notice to the same review a second time (for example from a stale second browser tab). | A red message says the notice is already in the review. The review still contains it only once. | | |
| A-36 | On a notice details page choose `Valve review` and click "Add to review". | You land on the review page and the notice count goes up by one. | | |
| A-37 | On the review page set one notice's Relevance to High and click its Save button; then reload the page. | "Rating and comment saved." appears. After the reload the notice still shows High, and the "High" summary box shows 1. | | |
| A-38 | In a notice comment type `<script>alert('x')</script> seal issue` and Save. | No alert pops up. The comment is shown as plain text including the angle brackets after the page reloads. | | |
| A-39 | Paste more than 4000 characters into a comment (the box stops at 4000) and Save. | The text is limited to 4000 characters, or a message says a comment can be at most 4000 characters. Nothing longer is stored. | | |
| A-40 | Write text in Findings and click Save findings; reload. | "Findings saved." appears and the text is still there after the reload. | | |
| A-41 | Set the status to Closed with the Set button. | "Review marked as Closed." and a dark Closed badge. The review is still editable. Set it back to Draft. | | |
| A-42 | Click Remove on one notice and confirm. | "Notice removed from the review." and the notice count drops by one. The notice itself is still found in `/Search`. | | |
| A-43 | Click Edit details, change the title and save. | The new title is shown on the review page and in `/Reviews`, which lists this review first (most recently updated). | | |
| A-44 | Open `/Reviews/Details/9999`, `/Reviews/Edit/9999` and `/Reviews/Delete/9999` (ids that do not exist). | Each shows the "Not found" page ("That review (or the notice in it) could not be found.") with HTTP 404. | | |
| A-45 | Switch to `customer1` in the Dev user drop-down and open `/Reviews/Details/1` (the employee's demo review). | Access is refused (HTTP 403). The employee's review is not shown. Switch back to the employee afterwards. (The owner check between two employees is covered by the unit tests `OtherEmployee_...`.) | | |
| A-46 | On the review page check the three links in the header: "Share with customers", "Customer feedback", "Report". | They point to `/Share/Manage/{id}`, `/Feedback/Review/{id}` and `/Report/Review/{id}`. On this branch they show the "not built on this branch yet" placeholder. | | |
| A-47 | Click Delete on a review, read the page, click "Yes, delete this review". | The page warns what will be removed. After confirming you return to `/Reviews` with "Review deleted." and the review is gone; the notices are still searchable. | | |
| A-48 | Send a POST to a review action without the anti-forgery token (for example with curl: `curl -X POST http://localhost:PORT/Reviews/Create -d Title=x`). | The request is rejected with HTTP 400 and no review is created. | | |

## US6: smart search

| Test No | Test (description and steps) | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|
| A-49 | Search for `pacemakr` (typo) with "Smart search" ticked. | "22 notices found." A note says no notice uses "pacemakr" and that "pacemaker" was searched; rows show `Matched: "pacemakr" matched "pacemaker" (typo fixed)`. | | |
| A-50 | Search for `respirator` with Smart search ticked. | Notices about ventilators are listed, with `matched synonym "ventilator"` in the Matched line. | | |
| A-51 | Search for `stitch` with Smart search ticked. | Notices about sutures are listed, each with a score and a Matched line naming the synonym. | | |
| A-52 | Look at the order and Score column of a smart search for `pacemaker`. | Rows are in descending Score order; a notice with the word in its trade name or product code name scores higher than one where it is only in the reason. | | |
| A-53 | Search for `ventilator xyzzyplug` with Smart search ticked. | No notice matches both words, so a yellow note says notices matching some of the words are shown, best matches first. | | |
| A-54 | Search for `ab` and then `cat` with Smart search ticked (very short words). | No crash. Short words are not "corrected" to other words; the page shows results or the friendly empty state. | | |
| A-55 | With Smart search ticked, leave the Keywords box empty and search; then try keyword `the`. | Both list all notices (smart search with no usable words behaves like an empty search). | | |
| A-56 | With Smart search ticked, search for `tracheostomy`, then change Sort by to "Firm A to Z". | After changing the sort, rows are in firm order (relevance ranking is replaced by the chosen sort). | | |
| A-57 | Open the details page of any notice and scroll to "Related notices". | Up to 5 related notices are listed with the reason ("Same product code ..." and/or "Shared terms: ..."). The notice itself is not in the list. | | |
| A-58 | Measure: run a smart search for the first time after starting the app, then run another. | Both complete without a noticeable delay (the first one builds the cached index; the second is quicker). Note the approximate times. | | |

## Start-up and import

| Test No | Test (description and steps) | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|
| A-59 | Delete `Hms.Web/hms.db*`, start the app and read the console. | The log shows "Notice import finished: 616 rows read, 583 imported, 33 duplicate recall numbers skipped, 0 invalid rows skipped". | | |
| A-60 | Stop and start the app again without deleting the database. | Nothing is imported again: `/Notices` still shows 583 notices and `/Reviews` shows one demo review (no second copy). | | |
