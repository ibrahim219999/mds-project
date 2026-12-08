# Product backlog

Priority uses MoSCoW. The template asks for around 12 user stories, 3-4 per member to lead. "Lead" means that member designs and implements the story.

## Employee side: led by Member A (Research Workbench)

| ID | User story | Priority | Acceptance criteria |
|---|---|---|---|
| US1 | As an employee, I want to search the recall notices by keyword so that I can find notices relevant to a device I am reviewing. | Must | A keyword (or several) is matched against trade name, product description, firm name, recall reason, product code name and recall number. Results show the count and the matching notices. An empty search lists everything. No match shows a friendly message. |
| US2 | As an employee, I want to filter and sort the results, and save a search, so that I can narrow down quickly and repeat a search later. | Must / Should | Filters: recall class, product code, firm, posted date range, ongoing vs terminated. Sort by date, class, firm. Results are paged. A search can be saved with a name, listed, re-run and deleted. |
| US3 | As an employee, I want to open a notice to see all its details so that I can judge whether it is relevant. | Must | Detail page shows every field, formatted dates, class explained in words, the reviews it is already part of, and an "Add to review" action. Unknown id gives a 404 page. |
| US4 | As an employee, I want to create a risk review and select notices into it so that my relevant notices are stored together. | Must | Create, edit, delete a review (title required). Add a notice to a review from the results or detail page; no duplicates; remove a notice; rate each notice's relevance. List of my reviews with counts and status. Employees only see their own reviews. |
| US5 | As an employee, I want to comment on each selected notice and write up findings so that my analysis is stored for later. | Must | A comment per selected notice (length limit, validated). A findings text and status for the review. The review page summarises notices by relevance. Changes are stored and shown on return. |
| US6 | As an employee, I want smarter search so that I still find notices when I use different words or make typos. | Could | Synonym expansion (for example "pacemaker" finds cardiac pulse generator), typo tolerance, results ranked by relevance with the score explained, and "related notices" on the detail page. |

## Access and collaboration side: led by Member B

| ID | User story | Priority | Acceptance criteria |
|---|---|---|---|
| US7 | As a user, I want to log in with my own account and only see what my role allows so that the data stays protected. | Must | Login and logout. Customers can register an account (Customer role only). Employees manage and list customer accounts. Employee pages reject customers (access denied page) and anonymous users go to login. Password rules are enforced. |
| US8 | As an employee, I want to share a review with chosen customers, and withdraw it, so that customers see only what I intend. | Must / Should | Pick one or more customers and share. Marks the review as Shared. Revoke a share. See who has access. Every share and revoke is written to the audit log. |
| US9 | As a customer, I want to open the findings shared with me so that I can review the relevant notices and the employee's comments. | Must | A list of only my active shares. A read-only view of the review: findings, each notice, and the employee's comments. Another customer's or an unshared review (even by typing the URL) gives access denied or not found. |
| US10 | As a customer, I want to add my own comments to a shared finding so that I can give my view to the company. | Must | Add a comment on the review or on one notice. Validated and length limited. Comments are shown encoded (no script injection). Comments appear in time order with author and role. |
| US11 | As an employee, I want to see and reply to customers' comments so that the discussion is recorded with the review. | Should | A feedback page per review listing customer comments, unread count and badge, reply, and mark as read. |
| US12 | As an employee, I want to generate a report of a risk review so that I can hand over a summary. | Could | A printable report page for a review (title, findings, notices by relevance with comments) and a PDF download. |

## Cross-cutting (done inside the stories above)

- Audit log for share, revoke, view and comment (B, with US8-US11).
- Validation and a friendly error page, no unhandled exceptions (both).
- Unit tests for the main business rules, and a manual test script of at least 20 cases per member (both).
