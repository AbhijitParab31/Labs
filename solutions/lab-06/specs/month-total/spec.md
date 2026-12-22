# Spec: the month total includes the last day

A change to existing code, so it starts with what the code does today.

## Today (as-is)
- `monthTotal` in `src/claims.ts` keeps claims with `date < end`, where `end` is the last day of the month.
- So a claim on the last day is listed in the table but left out of the total.
  For March 2026 the page shows a total of 4,900; with the 31 March train ticket (800) it should be 5,700.

## The change
- MODIFIED: `monthTotal` adds up every claim from the first to the last day of the month, both included,
  the same claims `claimsInMonth` returns.

## Acceptance criteria
- WHEN a claim is dated on the last day of the month, monthTotal SHALL include it.
- WHEN a claim is dated on the first day of the next month, monthTotal SHALL leave it out.
- WHEN the page shows March 2026, the total SHALL be 5,700.

## Must not change
- `claimsInMonth` and its test.
- The page layout and the table.
- No new npm packages.
