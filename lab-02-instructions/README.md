# Lab 2 · Instructions files: teach Copilot the team's rules once

**Time:** 25 minutes · **Stack:** .NET 10 minimal API + xUnit · **You practise:** `copilot-instructions.md`, `*.instructions.md` with `applyTo`, short prompts that follow your rules

## The example

A **meeting-room booking API**. `GET /api/rooms` and `GET /api/bookings` work. `POST /api/bookings` accepts almost anything: a booking that ends before it starts, a booking with no title, even a booking on top of another one.

Your team has rules for this, but Copilot doesn't know them. In this lab you write the rules down once, in files Copilot reads on every request, and then a **one-line prompt** is enough.

Goal tests in `tests/RoomBookings.Tests/GoalTests.cs` describe the rules. Three of them fail until you're done.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-02-instructions` folder.
2. **Terminal › Run Task › Run tests**.
   - **Expect:** `Failed: 3, Passed: 4`. The 3 failures are goal tests. That's correct at the start.

## Task 1 · See what Copilot does without rules (Ask mode)

1. Open `src/RoomBookings.Api/BookingEndpoints.cs`.
2. Set the chat picker to **Ask** and type:

   ```
   What should POST /api/bookings return for a booking that overlaps another one?
   ```

3. Notice the answer is a guess (often 400, sometimes "it depends"). Nothing in the repo says what your team wants.

## Task 2 · Write the repo-wide instructions

1. In the Explorer panel, click **New File** and type the path `.github/copilot-instructions.md`.
2. Paste this, then change anything that doesn't fit how *your* team works:

   ```markdown
   # Copilot instructions: Room bookings
   
   A small .NET 10 minimal API that books meeting rooms. All data is made up.
   
   ## Rules for every change
   - Keep changes small. Change only what the task needs.
   - Every change comes with xUnit tests. Run `dotnet test RoomBookings.slnx` to check.
   - No new NuGet packages.
   - Never commit, push or merge. A person reviews every change.
   ```

3. Save (Ctrl+S).

## Task 3 · Write the C# rules (only for .cs files)

1. Create `.github/instructions/csharp.instructions.md`.
2. Paste this. The three lines between `---` at the top must stay exactly as they are: `applyTo` makes the file apply only to `.cs` files.

   ```markdown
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
   ```

3. Save.

## Task 4 · Check Copilot reads your rules (Ask mode)

1. With `BookingEndpoints.cs` open, ask again:

   ```
   What should POST /api/bookings return for a booking that overlaps another one?
   ```

   - **Expect:** **409**, quoting your rule. Under the answer, click **References**: it lists `csharp.instructions.md`.

## Task 5 · A one-line prompt (Agent mode)

1. Set the picker to **Agent** and type just this:

   ```
   Make POST /api/bookings follow our rules. Run the tests.
   ```

2. Click **Allow** when Copilot asks to run `dotnet test`.
   - **Expect:** Copilot adds validation (400) and an overlap check (409), most likely in `BookingService`, and the tests pass.
3. Review the diff and click **Keep**.

## Done when

- **Terminal › Run Task › Run tests** shows `Failed: 0, Passed: 7`.
- Your prompt in Task 5 was one line. The detail came from the files you wrote in Tasks 2 and 3.

## Stretch

- Start the API (**Terminal › Run Task › Start the API**), open `src/RoomBookings.Api/RoomBookings.Api.http`, and send the overlapping booking: it now returns 409.
- Add a rule of your own (for example *"Bookings are at most 4 hours"*), then ask Copilot to apply it with a one-line prompt.

## Stuck?

Reference files are in `solutions/lab-02` at the top of the Labs repo.
