# Wireframes: Member A (Research Workbench)

Six screens for the employee side. Boxes are ASCII; `[ ]` is a checkbox, `( v)` a drop-down, `[ Button ]` a button.
All screens use the shared navbar (Home, Notices, Search, My reviews) and the Bootstrap 5 layout, and collapse to a single column on a phone.

## 1. Search and results (US1, US2)

```
+----------------------------------------------------------------------------------+
| Notices | Search | My reviews                                  Dev user: employee v |
+----------------------------------------------------------------------------------+
| Search recall notices                                                            |
| +------------------------------------------------------------------------------+ |
| | Keywords                                              [x] Smart search       | |
| | [ tracheal tube___________________________ ]  [ Search ] [ Clear ]            | |
| | All words must match: trade name, description, firm, reason, code, number     | |
| | v Filters and sorting                                                         | |
| |   Recall class (Any v)  Product code (Any v)  Firm contains [______]          | |
| |   Status (Any v)  Posted from [date]  Posted to [date]  Sort by (Newest v)    | |
| +------------------------------------------------------------------------------+ |
| Save this search as [ Open class I airway recalls ] [ Save search ]               |
| 94 notices found.  Showing 1-20 (page 1 of 5).                                    |
| Add selected notices to review ( Choose a review... v ) [ Add selected to review ]|
| +---+---------------------------------+-----------+-------+-----------+--------+ |
| |[ ]| Notice                          | Firm      | Class | Posted    | Status | |
| +---+---------------------------------+-----------+-------+-----------+--------+ |
| |[ ]| Cuffed Tracheal Tube (link)     | Alpha     |  I    | 10 Jan 20 | Ongoing| |
| |   | Z-0001-2020 . BSK CUFF, TRACHEAL|           |       |           |        | |
| |   | Inflatable cuff may leak air... |           |       |           |        | |
| +---+---------------------------------+-----------+-------+-----------+--------+ |
| < Previous  1 [2] 3 4 5  Next >                                                   |
+----------------------------------------------------------------------------------+
```

**Serves:** US1 (keyword search with count and friendly empty state), US2 (filters, sort, paging, save search), US4 (multi-select into a review).
**Rationale:** one form at the top keeps the most common action (type a keyword) in the first place the eye lands. The less common filters sit inside a collapsible section that opens by itself when a filter is in use, so the page stays simple but nothing is hidden when it matters. The count is announced as a live region and sits directly above the table so the employee sees at once whether to narrow the search. Checkboxes and the "Add selected" bar are above the table so a long list never pushes the action off screen. Paging links keep the whole query string so filters survive moving between pages.

## 2. Notice details (US3, US4, US6)

```
+----------------------------------------------------------------------------------+
| Search / Z-0001-2020                                                              |
| Cuffed Tracheal Tube  [Class I]  [Ongoing]                                        |
| Recall number Z-0001-2020                                                         |
| +------------------------------------------------------------------------------+ |
| | Class I (most serious): A reasonable probability that using the product will | |
| | cause serious adverse health consequences or death.                          | |
| +------------------------------------------------------------------------------+ |
| +-------------------------------------------------+ +--------------------------+ |
| | Notice details                                  | | Risk reviews             | |
| | Recall number   Z-0001-2020                     | | Already part of:         | |
| | Trade name      Cuffed Tracheal Tube            | |  - Demo: tracheal tube...| |
| | Firm            Alpha Corp (FEI 3001665800)     | | Add to review            | |
| | Product code    BSK - CUFF, TRACHEAL TUBE       | | ( Choose a review... v ) | |
| | Classified      10 January 2020                 | | [   Add to review     ]  | |
| | Posted          10 January 2020                 | | [ Create a new review ]  | |
| | Terminated      Not terminated (ongoing)        | +--------------------------+ |
| | Reason          Seal failure of the cuff.       |                              |
| | Description     (full text, line breaks kept)   |                              |
| +-------------------------------------------------+                              |
| Related notices                                                                   |
| | Notice (link)            | Class | Why related                              |    |
| | Tracheostomy Tube Plus   |  I    | Same product code (BSK). Shared terms: ... |  |
+----------------------------------------------------------------------------------+
```

**Serves:** US3 (every field, dates in words, class explained, reviews it is already in, unknown id gives a 404 page), US4 (add to one review), US6 (related notices).
**Rationale:** the plain-English class explanation comes before the data because the employee's first question is "how serious is this?", and the FDA class number alone does not answer it. Details are in a label/value list that is easy to scan; the long description is last and keeps its line breaks. The review panel sits beside the facts (below them on a phone) so the employee can decide and act without leaving the page, and it only offers reviews that do not already contain the notice.

## 3. My reviews list (US4)

```
+----------------------------------------------------------------------------------+
| My risk reviews                                                  [ New review ]   |
| +----------------------------+----------+--------+-------+------+----------+----+ |
| | Title                      | Device   | Status |Notices| High | Updated  |    | |
| +----------------------------+----------+--------+-------+------+----------+----+ |
| | Demo: tracheal tube cuff.. | Inflat.. | Draft  |   4   |  1   | 4 Dec 26 |Open| |
| |                            |          |        |       |      |          |Edit| |
| |                            |          |        |       |      |          |Del | |
| +----------------------------+----------+--------+-------+------+----------+----+ |
|  (empty state)  No reviews yet. A risk review stores the recall notices that      |
|  matter for one device...   [ Create your first review ]                          |
+----------------------------------------------------------------------------------+
```

**Serves:** US4 (list of own reviews with counts and status; only the employee's own reviews appear).
**Rationale:** a table suits this list because the employee compares reviews by status, size and recency. "High" counts show where the serious findings are without opening each review. The most recently updated review is first because that is usually the one being worked on. The empty state explains what a review is and offers the next step.

## 4. Review workspace (US4, US5)

```
+----------------------------------------------------------------------------------+
| My reviews / Demo: tracheal tube cuff recalls                                     |
| Demo: tracheal tube cuff recalls [Draft]   [Edit details][Share with customers]   |
| Device: Inflatable tracheal tube cuffs    [Customer feedback][Report][Delete]     |
| Findings summary by relevance                                                     |
| +---------+ +---------+ +---------+ +---------+                                   |
| |  High 1 | | Medium 1| |  Low 1  | |Not rated| 1                                 |
| +---------+ +---------+ +---------+ +---------+                                   |
| Selected notices (4)                                      [ Find more notices ]   |
| +------------------------------------------------------------------------------+ |
| | Cuffed Tracheal Tube [Class I]  Z-0001-2020 . BSK . Alpha Corp   [ Remove ]   | |
| | Relevance ( High v )  Your comment [ Seal failure matches the cuff... ] [Save]| |
| +------------------------------------------------------------------------------+ |
| | ... one card per notice ...                                                   | |
| +------------------------------------------------------------------------------+ |
| Findings                                              Status                      |
| [ multi-line findings text .................. ]      ( Draft v ) [ Set ]         |
| [ Save findings ]                                                                 |
+----------------------------------------------------------------------------------+
```

**Serves:** US4 (add, remove, rate), US5 (comment per notice, findings, status, summary by relevance).
**Rationale:** the summary counts come first because they answer "where does this review stand?" at a glance. Each selected notice is a card with its own small form, so one rating or comment is saved on its own without a long page-wide form that could lose work. Notices are ordered High first so the important ones are at the top. Findings and status are at the end because they are written after reading the notices. The links to sharing, feedback and report are grouped in the header as the next steps once the review is ready.

## 5. Saved searches (US2)

```
+----------------------------------------------------------------------------------+
| My saved searches                                              [ New search ]     |
| +---------------------------+------------------------------+-----------+--------+ |
| | Name                      | Criteria                     | Saved on  |        | |
| +---------------------------+------------------------------+-----------+--------+ |
| | Open class I airway       | Keywords: tracheal; Class I; | 4 Dec 26  |[ Run ] | |
| |                           | Ongoing                      |           |[Delete]| |
| +---------------------------+------------------------------+-----------+--------+ |
|  (empty state)  No saved searches yet. Run a search, then use "Save search"...    |
+----------------------------------------------------------------------------------+
```

**Serves:** US2 (save with a name, list, re-run, delete; each employee sees only their own).
**Rationale:** the criteria are shown in words next to the name so the employee can tell two similar searches apart without running them. "Run" is the primary button because re-running is the reason to save; "Delete" asks for confirmation. Saving happens from the search results page, where the criteria are already on screen, so there is no second form to fill in.

## 6. Smart search results with explanation (US6)

```
+----------------------------------------------------------------------------------+
| Keywords [ pacemakr_____________ ] [x] Smart search  [ Search ] [ Clear ]         |
| 22 notices found.  Showing 1-20 (page 1 of 2).                                    |
| No notice uses "pacemakr"; also searched for "pacemaker".                         |
| "pacemaker" also searched as: cardiac pulse generator, pulse generator, ...       |
| +---+--------------------------------------+---------+-------+--------+--------+ |
| |[ ]| Notice                               | Firm    | Class | Status | Score  | |
| +---+--------------------------------------+---------+-------+--------+--------+ |
| |[ ]| Pacemaker, external (link)           | Zoll    |  II   | Ongoing|  4.0   | |
| |   | Z-1234-2016 . DRO PACEMAKER, CARDIAC |         |       |        |        | |
| |   | Matched: "pacemakr" matched "pacemaker" (typo fixed) in product code name  | |
| +---+--------------------------------------+---------+-------+--------+--------+ |
| If nothing matched every word: "No notice matched all of your words, so notices  |
| matching some of them are shown, best matches first."                             |
+----------------------------------------------------------------------------------+
```

**Serves:** US6 (synonyms, typo tolerance, ranking by relevance with the score explained).
**Rationale:** smart search changes what the employee asked for, so the page says exactly what it did (corrected word, synonyms searched) above the table, and every row says why it matched. That keeps the result trustworthy instead of a black box. Results are ordered by score, which is shown in its own column; choosing another sort order switches ranking off. The "some words" notice appears only when the strict match found nothing.
