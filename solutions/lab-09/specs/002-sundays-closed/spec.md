# Spec: Sundays don't count

## Why
The library is closed on Sundays, so a Sunday shouldn't count as a late day.

## The change
- MODIFIED: days late no longer count Sundays.

## Acceptance criteria
- WHEN a book due Fri 8 Jan 2027 comes back Mon 11 Jan THE SYSTEM SHALL say `2 days late: Rs 10`.
- WHEN a book due Sat 9 Jan 2027 comes back Mon 11 Jan THE SYSTEM SHALL count 1 day late.
- WHEN a book comes back from Mon 4 Jan to Thu 7 Jan 2027 THE SYSTEM SHALL still say `3 days late: Rs 15`.

## Must not change
- Rs 5 a day, and at most Rs 100 for one book.
- The 7 tests in `LateFinesTests`.

## Tests that change on purpose
- None of the existing tests. The new characterisation tests from T1 change in T2.

## Out of scope
- Public holidays.

## Open questions
- None.
