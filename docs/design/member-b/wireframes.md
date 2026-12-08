# Member B wireframes (Access and Collaboration)

Six low-fidelity wireframes for the screens built in this slice. They are drawn in ASCII so they stay in the repository next to the code. Each one names the user story it serves and the design reasoning. Layout uses Bootstrap 5 (navbar on top, one centred content column or card grid).

Common navbar (all screens): `ANDtr Recall Notices | Home | [role links] | [account links]`. Role links are `Shared with me` for customers and `Customers (unread badge)` for employees. Account links are `Log in | Register` when anonymous, or `user name | Log out` when signed in.

---

## WF1. Login and Register (US7)

```
+--------------------------------------------------------------+
| ANDtr Recall Notices   Home               Log in  Register   |
+--------------------------------------------------------------+
|                 Log in                                       |
|                 +--------------------------------------+     |
|                 | ! The email address or password is   |     |
|                 |   not correct.                       |     |
|                 +--------------------------------------+     |
|                 Email address                                |
|                 [ customer1@acme-hospital.test        ]      |
|                 Password                                     |
|                 [ ********                            ]      |
|                 [x] Remember me                              |
|                 [            Log in                   ]      |
|                 New customer? Create an account              |
+--------------------------------------------------------------+

+--------------------------------------------------------------+
|                 Create a customer account                    |
|                 Your name        [                    ]      |
|                 Organisation     [                    ]      |
|                 Email address    [                    ]      |
|                 Password         [                    ]      |
|                   At least 8 characters, upper, lower,       |
|                   digit and symbol                           |
|                 Confirm password [                    ]      |
|                 [ Create account ]  I already have an account|
+--------------------------------------------------------------+
```

**User story:** US7 (log in with my own account and only see what my role allows).

**Rationale:** Customers are hospital or clinic staff who do not use the system daily, so the form is short and one column. The error message is deliberately the same for a wrong password and an unknown email (no account enumeration). The password rule is printed under the field so the user does not learn it by failing. There is no role choice on the registration form: a self-registered account is always a Customer, which keeps privilege decisions with the employee side. When development authentication is on, the login page shows an explanation instead of silently doing nothing.

---

## WF2. Manage sharing (employee) (US8)

```
+--------------------------------------------------------------------+
| My reviews > Demo: infusion pump shared review > Sharing           |
+--------------------------------------------------------------------+
| Share "Demo: infusion pump shared review"   [Customer feedback]    |
| Device: IP-200 pump - Status: [Shared]       [Report]              |
|                                                                    |
| [ Review shared. The customer can now see it in their portal. ]    |
|                                                                    |
| +- Share with a customer ----------------------------------------+ |
| | Customer [ Choose a customer...              v ]   [ Share ]   | |
| +----------------------------------------------------------------+ |
|                                                                    |
| Who has access (1)                                                 |
| +----------------+-------------+--------------------+-----------+  |
| | Customer       | Organisation| Shared (UTC)       |           |  |
| | Chris Customer | Acme Hosp.  | 02 Dec 2026 09:00  | [Revoke]  |  |
| +----------------+-------------+--------------------+-----------+  |
|                                                                    |
| Withdrawn access                                                   |
| | Casey Customer | ZenMed      | 01 Dec ...         | 03 Dec ... | |
+--------------------------------------------------------------------+
```

**User story:** US8 (share a review with chosen customers and withdraw it).

**Rationale:** The employee's two questions are "who can see this?" and "how do I stop it?", so the current access table is the biggest element and every row has its own Revoke button (with a confirm prompt, because revoking is an immediate security action). The dropdown lists only customers who do not already have access, which prevents duplicate shares by design. The status badge shows the effect of sharing. Withdrawn access stays visible in a muted table so the employee can see the history (this mirrors the audit log). Links to feedback and the report are on the same page because that is the natural next step.

---

## WF3. Customer portal list (US9)

```
+--------------------------------------------------------------+
| ANDtr Recall Notices  Home  Shared with me   chris@...  Log out
+--------------------------------------------------------------+
| Findings shared with me                                      |
|                                                              |
| +-----------------------------+ +---------------------------+|
| | Demo: infusion pump shared  | | (next shared review)      ||
| |  review                     | |                           ||
| | Device: IP-200 pump         | |                           ||
| | Shared by: Erin Employee    | |                           ||
| | Shared on: 02 Dec 2026 09:00| |                           ||
| | [3 comment(s)]      [ Open ]| |                           ||
| +-----------------------------+ +---------------------------+|
|                                                              |
| (empty state) Nothing has been shared with you yet. When     |
| ANDtr shares a risk review with you it will appear here.     |
+--------------------------------------------------------------+
```

**User story:** US9 (open the findings shared with me).

**Rationale:** A customer has one question: "what has ANDtr sent me?". Cards show only what is needed to recognise a review (title, device, who shared it, when) and one clear action. The list is built from the customer's own active shares only, so it can never hint at reviews belonging to other customers. The comment count lets the customer see where a discussion is already running. The empty state explains what will happen so a new customer does not think the account is broken.

---

## WF4. Customer shared review view with comment box (US9, US10)

```
+--------------------------------------------------------------------+
| Shared with me > Demo: infusion pump shared review                 |
+--------------------------------------------------------------------+
| Demo: infusion pump shared review                                  |
| Device: IP-200 - Shared by Erin Employee on ... - [Read only]      |
|                                                                    |
| +- Findings ------------------------------------------------------+|
| | Two of the three notices affect pump software or tubing ...     ||
| +-----------------------------------------------------------------+|
|                                                                    |
| Recall notices (3)                                                 |
| +-----------------------------------------------------------------+|
| | DEMO-0001-2026 - IP-200 Pump     [Class I] [Relevance: High]    ||
| | Product ........ IP-200 volumetric infusion pump ...            ||
| | Firm ........... Fictional Infusion Systems Ltd                  ||
| | Reason ......... A software fault can stop the pump ...          ||
| | Dates .......... Classified ... Posted ... Ongoing               ||
| |  | ANDtr comment: Directly affects the release you run ...      ||
| +-----------------------------------------------------------------+|
| (more notice cards)                                                |
|                                                                    |
| Comments (3)                                                       |
| | Chris Customer [Customer] (you)            02 Dec 2026 06:00 UTC ||
| | About notice: DEMO-0001-2026                                     ||
| | We run this version on 12 pumps. Is a visit included?            ||
| | Erin Employee [Employee]                   02 Dec 2026 07:00 UTC ||
| | Yes, the manufacturer covers the update.                         ||
|                                                                    |
| +- Add a comment -------------------------------------------------+|
| | About [ The whole review           v ]                           ||
| | [ textarea ........................................ ]           ||
| |                                            0 / 2000             ||
| | [ Post comment ]                                                 ||
| +-----------------------------------------------------------------+|
+--------------------------------------------------------------------+
```

**User story:** US9 (read-only view of findings, notices and employee comments) and US10 (add my own comment).

**Rationale:** The page reads top to bottom in the order a customer decides things: conclusion first (findings), then evidence (notices with the relevance badge and class colour), then discussion. The "Read only" badge sets expectations: nothing on the page except the comment box can be changed. Notice cards show the key fields the employee saw, so the customer does not need the search tool. The employee's per-notice comment is visually distinct (blue left border) from customer comments (grey). The comment box offers "the whole review" or one notice from the review, which is exactly the two cases in the acceptance criteria, and a live character counter makes the 2000 limit visible before it is hit. Comments are shown with author, role and UTC time in time order.

---

## WF5. Employee feedback page (comments and reply) (US11)

```
+--------------------------------------------------------------------+
| Customer feedback > Demo: infusion pump shared review              |
+--------------------------------------------------------------------+
| Feedback on "Demo: infusion pump shared review"                    |
| Status: [Shared] - Shared with: Chris Customer (Acme Hospital)     |
|                                       [Manage sharing] [Report]    |
|                                                                    |
| Comments (3) [1 unread]                    [ Mark all as read ]    |
| | Chris Customer [Customer]      02 Dec 06:00 UTC  (read)        | |
| | Erin Employee  [Employee]      02 Dec 07:00 UTC                | |
| |#Chris Customer [Customer]      03 Dec 04:00 UTC  (UNREAD, amber)|
| |  Please also let us know when the Class I notice is terminated.| |
|                                                                    |
| > Mark single comments as read                                     |
|                                                                    |
| +- Reply --------------------------------------------------------+ |
| | Replies are visible to every customer this review is shared    | |
| | with.                                                          | |
| | About [ The whole review v ]                                   | |
| | [ textarea ................................... ]  0 / 2000    | |
| | [ Send reply ]                                                 | |
| +----------------------------------------------------------------+ |
+--------------------------------------------------------------------+
```

The overview at `/Feedback` is a table of the employee's shared or commented reviews with a red unread badge per row, and the navbar "Customers" menu shows the total unread count.

**User story:** US11 (see and reply to customers' comments).

**Rationale:** Employees need to find out quickly that a customer wrote something, so unread comments are highlighted in amber, counted in a badge on the page and in the navigation, and sorted to the top of the overview. "Mark all as read" is one click for the common case, with per-comment marking tucked away. The reply form sits under the thread so the employee answers in context, and a short warning states who will see the reply (all customers with access), which prevents accidentally disclosing one customer's details to another.

---

## WF6. Report preview (US12)

```
+--------------------------------------------------------------------+
| < Back to the review                      [ Print ] [Download PDF] |   (hidden when printing)
+--------------------------------------------------------------------+
| RISK REVIEW REPORT                                                 |
| Demo: infusion pump shared review                                  |
| Device under review   IP-200 volumetric infusion pump              |
| Status                Shared                                       |
| Prepared by           Erin Employee                                |
| Shared with           Chris Customer (Acme Hospital)               |
| Generated             04 Dec 2026 09:30 UTC                        |
|                                                                    |
| Findings                                                           |
|   Two of the three notices affect pump software ...                |
|                                                                    |
| Summary by relevance                                               |
| +------+--------+-----+-----------+-------+                        |
| | High | Medium | Low | Not rated | Total |                        |
| |  1   |   1    |  1  |    0      |   3   |                        |
| +------+--------+-----+-----------+-------+                        |
|                                                                    |
| Notices (highest relevance first)                                  |
| +-----------------------------------------------------------------+|
| | DEMO-0001-2026 - IP-200 Pump         [Class I] [High]           ||
| | Fictional Infusion Systems Ltd - posted 25 Oct 2026             ||
| | Reason: A software fault can stop the pump ...                  ||
| | Comment: Directly affects the release you run ...               ||
| +-----------------------------------------------------------------+|
+--------------------------------------------------------------------+
```

**User story:** US12 (generate a report of a risk review).

**Rationale:** The report is a handover document, so it leads with identity (what, who, when, shared with whom) and the conclusion, then a small summary table before the detail. Notices are ordered by relevance so the most important evidence is read first. The on-screen toolbar is hidden by a print stylesheet so "Print" produces a clean page, and the same data builds the PDF, so both formats always agree.
