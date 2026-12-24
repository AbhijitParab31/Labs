# Lab 9 · Specs for existing code: change working code safely

**Time:** 35 minutes · **Stack:** .NET console app + xUnit · **You practise:** `as-is.md`, pinning today's behaviour with tests, a test that fails on purpose, the smallest change, and "must not change"

## The example

A small **library late-fines** app that already works: Rs 5 for each day a book is late, never more than Rs 100. It has 7 passing tests.

The head librarian sends a change (`requests/002-sundays-closed.md`): the library is closed on Sundays, so **Sundays must not count**. A book due Friday 8 January 2027 and returned Monday 11 January is **3 days late (Rs 15)** today. It should be **2 days (Rs 10)**.

Changing working code is where real risk is, so you'll do it in three moves:

1. **Pin today:** tests that say what the app does now. They pass.
2. **Change those tests** to the new numbers. They fail, on purpose.
3. **Change the code**, the smallest change, until every test passes.

If any **other** test turns red along the way, the change broke something it shouldn't have.

You'll use the same four commands as Lab 8. Because the code already exists, `/spec-write` also writes `as-is.md` (what the code does today), and `/spec-tasks` plans the three moves as T1, T2 and T3.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-09-spec-existing-code` folder. Click **Yes** if it asks whether you trust the authors.
2. **Terminal › Run Task › Run tests**. The first run downloads xUnit, so it takes a minute.
   - **Expect:** `Failed: 0, Passed: 7`.
3. **Terminal › Run Task › Show the fine: due Fri 8 Jan, returned Mon 11 Jan 2027**.
   - **Expect:** `Due Fri 8 Jan 2027, returned Mon 11 Jan 2027: 3 days late: Rs 15`. That's the number to fix.
4. Open Copilot Chat (**Ctrl+Alt+I**). Click **+** (New Chat), set the picker to **Agent**, and check that the mode under the chat box shows **Interactive**, not **Plan**.

**Never type the plain `/plan`.** It starts VS Code's built-in Plan mode, which writes no file.

## Task 1 · Read the request and today's code

Open `requests/002-sundays-closed.md`, then `src/LibraryFines.Core/LateFines.cs`. Find the line that counts days late.

## Task 2 · Write down today, then the change

1. Type and press **Enter**:

   ```
   /spec-write requests/002-sundays-closed.md specs/002-sundays-closed
   ```

   - **Expect:** two new files in `specs/002-sundays-closed`:
     - `as-is.md`: today, due Fri 8 Jan and back Mon 11 Jan is **3 days, Rs 15**; due Sat 9 Jan and back Mon 11 Jan is **2 days**; and no test spans a Sunday.
     - `spec.md`: **MODIFIED** days late skip Sundays; criteria for **2 days, Rs 10** and **1 day**; and under *Must not change*: Rs 5 a day, the Rs 100 cap, and the 7 existing tests.
2. Review both. If *Must not change* doesn't mention the Rs 100 cap and the existing tests, add them. Click **Keep**.

## Task 3 · Plan it and split it into tasks

1. Type and press **Enter**:

   ```
   /spec-plan specs/002-sundays-closed
   ```

   - **Expect:** `plan.md`. Click **Keep**.
2. Type and press **Enter**:

   ```
   /spec-tasks specs/002-sundays-closed
   ```

   - **Expect:** `tasks.md` with **T1** pin today's numbers, **T2** change them to the new numbers, **T3** change the code. Click **Keep**.

## Task 4 · Pin today (T1)

1. Type and press **Enter**, then click **Allow** when it asks to run `dotnet test`:

   ```
   /spec-implement T1 specs/002-sundays-closed
   ```

   - **Expect:** new tests that pin today's numbers (3 days and Rs 15; 2 days). **All tests pass.** It stops.
2. Click **Keep**.

## Task 5 · Turn it red, on purpose (T2)

1. Type and press **Enter**, then click **Allow**:

   ```
   /spec-implement T2 specs/002-sundays-closed
   ```

   - **Expect:** those tests now say 2 days, Rs 10 and 1 day. `dotnet test`: **those tests fail**, and the 7 old tests still pass.
2. Click **Keep**. The red tests describe exactly the change you're about to make.

## Task 6 · Make the smallest change (T3)

1. Type and press **Enter**, then click **Allow**:

   ```
   /spec-implement T3 specs/002-sundays-closed
   ```

   - **Expect:** a small change to `DaysLate` in `LateFines.cs`. `dotnet test`: **all tests pass**.
2. Read the diff: only `LateFines.cs` changed in `src/`. Click **Keep**.
3. **Terminal › Run Task › Show the fine: due Fri 8 Jan, returned Mon 11 Jan 2027**.
   - **Expect:** `2 days late: Rs 10`.

## Done when

- Every task in `specs/002-sundays-closed/tasks.md` is ticked.
- **Run tests** shows `Failed: 0`, including the 7 original tests.
- The fine for due Fri 8 Jan, back Mon 11 Jan is **2 days late: Rs 10**.

## Stretch

Ask Copilot, in **Ask** mode: `Which acceptance criterion in #file:specs/002-sundays-closed/spec.md would have caught a bug that also skipped Saturdays?` If none would, add one to the spec and a test for it.

## Stuck?

A reference `as-is.md`, `spec.md`, code and tests are in `solutions/lab-09` at the top of the Labs repo. Your files will differ: what counts is the check above.
