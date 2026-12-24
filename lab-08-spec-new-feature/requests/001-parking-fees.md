<!-- About this file: the request, in the facilities team's words. /spec-write turns it into a spec. -->
# Request: a parking fee calculator

**From:** the facilities team

Our office car park charges visitors by the hour, and the security desk works it out by hand. Please build a small console app.

**The rules**

- Up to 30 minutes is free.
- After that, Rs 20 for every started hour, counted from entry. So 1 hour 10 minutes is 2 started hours: Rs 40.
- Never more than Rs 150 for one visit.
- Entry and exit are on the same day, as HH:mm in 24-hour time. An exit before the entry is a mistake: say so.

**How we want to use it**

```
fee 09:00 10:10
```

should print

```
Parked 1 h 10 min: Rs 40
```

**Examples to check**

- 09:00 to 09:25 costs Rs 0.
- 09:00 to 10:10 costs Rs 40.
- 08:00 to 17:00 costs Rs 150 (9 hours would be Rs 180, but the most is Rs 150).

**Not needed now:** overnight stays, monthly passes, taking payments.
