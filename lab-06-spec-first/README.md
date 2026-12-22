# Lab 6 · Spec first: fix a bug in existing code, test first

**Time:** 30 minutes · **Stack:** React 19 + TypeScript + Vitest · **You practise:** writing a brownfield spec, a failing test before the fix, the smallest change

## The example

An **expense claims** page for March 2026. The table lists four claims, but the **total is wrong**: the train ticket on 31 March is in the table and missing from the total. All the existing tests pass, because none of them checks the last day of a month.

You'll fix it the safe way: write down what the code does **today**, what **changes**, and what **must not change**. Then prove the bug with a failing test, and only then make the smallest fix.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-06-spec-first` folder.
2. **Terminal › Run Task › Install packages (first time only)**. Wait for it to finish.
3. **Terminal › Run Task › Run tests**.
   - **Expect:** every test passes (4 tests). The bug isn't covered by any test yet.
4. **Terminal › Run Task › Start the page**.
   - **Expect:** four claims (450, 3,200, 1,250, 800) and a **Total of 4,900**. It should be **5,700**.

## Task 1 · Understand today's code (Ask mode)

1. Open `src/claims.ts`.
2. Set the chat picker to **Ask** and type:

   ```
   Why does the March 2026 total on the page leave out the 31 March claim? Point to the line.
   ```

   - **Expect:** the `claim.date < end` line in `monthTotal`, compared with `<=` in `claimsInMonth`.

## Task 2 · Write the spec

1. Copy `specs/TEMPLATE.md` to a new file, `specs/month-total/spec.md`.
2. Fill it in **in your own words**. It should cover:
   - **Today:** what `monthTotal` does, and what the page shows (4,900).
   - **The change:** the total includes the first and the last day.
   - **Acceptance criteria:** last day included, first day of the next month left out, March total 5,700.
   - **Must not change:** `claimsInMonth`, the page layout, no new packages.
3. Optional: ask Copilot to check it, in **Ask** mode: `What's unclear or missing in #file:specs/month-total/spec.md? Ask, don't guess.`

## Task 3 · Prove the bug first (Agent mode)

1. Set the picker to **Agent** and type:

   ```
   Follow #file:specs/month-total/spec.md. First add tests for its acceptance criteria in a new file in src/__tests__/. Run npm test and show that they fail. Do not change src/claims.ts yet.
   ```

2. Click **Allow** to run the tests.
   - **Expect:** the new tests for the last day and for the March total **fail**. The others pass.

## Task 4 · Make the smallest fix (Agent mode)

1. Type:

   ```
   Now make the smallest change to src/claims.ts that passes every test. Respect the spec's "Must not change" list. Run npm test.
   ```

   - **Expect:** one change, `<` to `<=` in `monthTotal`, and all tests pass.
2. Review the diff and click **Keep**.
3. Reload the page in the browser.
   - **Expect:** the total is **5,700**.

## Done when

- **Terminal › Run Task › Run tests** shows every test passing, including your new ones.
- The page shows **Total 5,700**.
- Your spec says what must not change, and Copilot's diff respected it.

## Stretch

Both functions now repeat the same filter. In **Agent** mode ask: `Refactor claims.ts so monthTotal reuses claimsInMonth. No behaviour change. Run npm test.` The tests you wrote prove nothing broke.

## Stuck?

Reference files, including a finished spec, are in `solutions/lab-06` at the top of the Labs repo.
