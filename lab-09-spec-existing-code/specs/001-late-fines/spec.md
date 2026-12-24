# Spec: late fines

## Why
Librarians work out late fines by hand, and borrowers get different answers at different desks.

## The change
- ADDED: work out the fine for one book from its due date and the date it came back.
- ADDED: a console command `fine <due> <returned>`.

## Acceptance criteria
- WHEN a book comes back on or before its due date THE SYSTEM SHALL charge Rs 0.
- WHEN a book comes back 1 day late THE SYSTEM SHALL charge Rs 5.
- WHEN a book comes back from Mon 4 Jan to Thu 7 Jan 2027 THE SYSTEM SHALL say `3 days late: Rs 15`.
- WHEN a book is very late THE SYSTEM SHALL charge at most Rs 100.

## Must not change
- Nothing yet: this was a new app.

## Tests that change on purpose
- None.

## Out of scope
- Paying fines, reminders, renewals.

## Open questions
- None.
