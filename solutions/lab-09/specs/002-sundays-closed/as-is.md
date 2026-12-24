# As-is: Sundays don't count

## What the code does today
- `LateFines.DaysLate`: counts every calendar day after the due date, Sundays included.
- `LateFines.Fine`: Rs 5 a day, at most Rs 100.

## Numbers with the sample dates
- Due Fri 8 Jan 2027, back Mon 11 Jan: `3 days late: Rs 15`.
- Due Sat 9 Jan 2027, back Mon 11 Jan: 2 days late.

## Tests that cover it today
- `LateFinesTests` (7 tests): none of them spans a Sunday, except the Rs 100 cap.

## Gaps
- No test covers a loan that spans a Sunday.
