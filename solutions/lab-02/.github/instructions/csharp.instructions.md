---
applyTo: '**/*.cs'
---
# C# rules
- Business rules live in `BookingService`. Endpoints only turn HTTP into a service call.
- Endpoints return `TypedResults`.
- Bad input returns **400** with `TypedResults.ValidationProblem`, listing every problem at once:
  missing room, title, start or end, or an end that is not after the start.
- A booking that overlaps another booking in the same room returns **409** with `TypedResults.Problem`.
- Two bookings overlap when each one starts before the other ends. Back-to-back bookings are fine.
