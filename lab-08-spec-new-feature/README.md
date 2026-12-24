# Lab 8 · Specs for a new feature: build an app from a request

**Time:** 35 minutes · **Stack:** .NET console app + xUnit · **You practise:** the four commands `/spec-write`, `/spec-plan`, `/spec-tasks`, `/spec-implement`, and reviewing each file before the next step

## The example

The facilities team wants a **parking fee calculator**: up to 30 minutes is free, then Rs 20 for every started hour, never more than Rs 150. Their request is in `requests/001-parking-fees.md`, with three examples to check.

The projects exist but are empty. Instead of asking Copilot to "build a parking app" and hoping, you'll go request, spec, plan, tasks, code, and check each file before the next step.

Each command is a prompt file in `.github/prompts/`. You always type the folder after it, so Copilot knows where the files go.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-08-spec-new-feature` folder. Click **Yes** if it asks whether you trust the authors.
2. **Terminal › Run Task › Run tests**. The first run downloads xUnit, so it takes a minute.
   - **Expect:** `Build succeeded` and no tests yet.
3. **Terminal › Run Task › Show the three example fees**.
   - **Expect:** `Parking fees is not built yet.` three times.
4. Open Copilot Chat (**Ctrl+Alt+I**). Click **+** (New Chat), set the picker to **Agent**, and check that the mode under the chat box shows **Interactive**, not **Plan**. Type `/` and check that **spec-write**, **spec-plan**, **spec-tasks** and **spec-implement** are listed. Press **Esc**.

**Never type the plain `/plan`.** It starts VS Code's built-in Plan mode, which writes no file.

## Task 1 · Read the request

Open `requests/001-parking-fees.md`. Note the three examples at the end: your finished app must give exactly those numbers.

## Task 2 · Write the spec

1. In the chat, type and press **Enter**:

   ```
   /spec-write requests/001-parking-fees.md specs/001-parking-fees
   ```

   - **Expect:** a new file `specs/001-parking-fees/spec.md`, and no code. Copilot stops and asks you to review.
2. Review it like a colleague's work. Check:
   - each of the three examples from the request is an acceptance criterion, written as **WHEN … THE SYSTEM SHALL …**;
   - exit before entry is covered;
   - **Out of scope** lists overnight stays, passes and payments;
   - **Open questions**: Copilot may ask whether exactly 30 minutes is free. Answer it **in the spec**: under Acceptance criteria add `WHEN a car parks from 09:00 to 09:30 THE SYSTEM SHALL charge Rs 0.` and delete the question.
3. Click **Keep**, and save any edits you made.

## Task 3 · Plan it

1. Type and press **Enter**:

   ```
   /spec-plan specs/001-parking-fees
   ```

   - **Expect:** `plan.md` in the same folder: the files to change, and **one test for each acceptance criterion**. No code.
2. Check the *Tests* table: every criterion from your spec has a test. If one is missing, say so in the chat. Then click **Keep**.

## Task 4 · Split it into tasks

1. Type and press **Enter**:

   ```
   /spec-tasks specs/001-parking-fees
   ```

   - **Expect:** `tasks.md` with 3 to 5 small tasks, T1, T2 and so on. Each names its files, starts with its test, and says when it's done.
2. Click **Keep**.

## Task 5 · Build it, one task at a time

1. Type and press **Enter**, then click **Allow** when it asks to run `dotnet test`:

   ```
   /spec-implement T1 specs/001-parking-fees
   ```

   - **Expect:** the test is written first and **fails** (or doesn't build yet). Then the smallest code to pass it; `dotnet test` **passes**. T1 is ticked in `tasks.md`, and Copilot stops.
2. Review the diff and click **Keep**.
3. Repeat for each task: `/spec-implement T2 specs/001-parking-fees`, then T3, and so on, until every task in `tasks.md` is ticked.

## Task 6 · Check against the request

1. **Terminal › Run Task › Run tests**.
   - **Expect:** `Failed: 0` and about 6 or more tests passed.
2. **Terminal › Run Task › Show the three example fees**.
   - **Expect:**

     ```
     Parked 0 h 25 min: Rs 0
     Parked 1 h 10 min: Rs 40
     Parked 9 h 0 min: Rs 150
     ```

   If a number is wrong, find the acceptance criterion that should have caught it. Was it missing from the spec, or did a test not check it?

## Done when

- Every task in `specs/001-parking-fees/tasks.md` is ticked.
- **Run tests** shows `Failed: 0`.
- **Show the three example fees** prints Rs 0, Rs 40 and Rs 150.

## Stretch

The facilities team adds a rule: *a lost ticket costs Rs 300*. Write it as a new request, `requests/002-lost-ticket.md`, then run `/spec-write requests/002-lost-ticket.md specs/002-lost-ticket`. Notice that it now writes an `as-is.md` as well, because the code already exists. Lab 9 is all about that.

## Stuck?

A reference spec and working code are in `solutions/lab-08` at the top of the Labs repo. Your files will differ: what counts is the check in Task 6.
