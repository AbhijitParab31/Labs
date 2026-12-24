# Spec: parking fees

## Why
The security desk works out visitor parking fees by hand, which is slow and sometimes wrong.

## The change
- ADDED: work out the fee for one visit from its entry and exit times.
- ADDED: a console command `fee <entry> <exit>` that prints the time parked and the fee.

## Acceptance criteria
- WHEN a car parks from 09:00 to 09:25 THE SYSTEM SHALL charge Rs 0.
- WHEN a car parks from 09:00 to 09:30 THE SYSTEM SHALL charge Rs 0.
- WHEN a car parks from 09:00 to 09:31 THE SYSTEM SHALL charge Rs 20.
- WHEN a car parks from 09:00 to 10:10 THE SYSTEM SHALL charge Rs 40.
- WHEN a car parks from 08:00 to 17:00 THE SYSTEM SHALL charge Rs 150.
- WHEN the exit is before the entry THE SYSTEM SHALL refuse it and say why.
- WHEN someone runs `fee 09:00 10:10` THE SYSTEM SHALL print `Parked 1 h 10 min: Rs 40`.

## Must not change
- Nothing yet: this is a new app.

## Tests that change on purpose
- None.

## Out of scope
- Overnight stays, monthly passes, taking payments.

## Open questions
- None. (Exactly 30 minutes counts as free: confirmed with the facilities team.)
