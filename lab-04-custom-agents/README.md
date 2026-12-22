# Lab 4 · Custom agents: a test writer and a reviewer

**Time:** 30 minutes · **Stack:** .NET (C# class library + xUnit) · **You practise:** writing `.agent.md` files, limiting tools, handoffs, reading an agent's report

## The example

An **invoice calculator**. It adds up the lines, takes 10% off orders of 1,000 or more, and adds 20% tax. The rules are written in the code's comments. There's only one test.

You'll build two custom agents: a **test-writer** that may edit test files only, and a **reviewer** that may only read. The test-writer's rules say: if the code breaks its own rules, *report it with a failing test, don't fix it*. Somewhere in this calculator, the code and its rules disagree. Let the agent find it.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-04-custom-agents` folder.
2. **Terminal › Run Task › Run tests**.
   - **Expect:** `Failed: 0, Passed: 1`.

## Task 1 · Create the test-writer agent

1. In the Explorer panel, click **New File** and type the path `.github/agents/test-writer.agent.md`.
2. Paste this and save:

   ```markdown
   ---
   name: test-writer
   description: Writes xUnit tests for this repo's C# code. Edits test files only.
   tools: ['read', 'search', 'edit', 'execute']
   handoffs:
     - label: Review the tests
       agent: reviewer
       prompt: Review the tests just written and the code they cover.
       send: false
   ---
   You write tests the way this team does.
   
   1. Read the code and its comments. List every behaviour a caller can see, including the edges
      (exact limits, zero, rounding, bad input). Show the list before writing anything.
   2. Write one xUnit test per behaviour in `tests/Invoicing.Tests/`, in the style of
      `InvoiceCalculatorTests.cs`.
   3. Run `dotnet test Invoicing.slnx` and show the summary line.
   
   ## Rules
   - Edit test files only. Never change the code under test.
   - If the code doesn't match its own comments or rules, say so in your report and keep a failing
     test that proves it. Do not fix the code.
   - Never delete, skip or loosen an existing test.
   - Never commit, push or merge.
   ```

   - `tools` is what the agent may use. It can run commands (to run tests) but its rules say test files only.
   - `handoffs` adds a button that passes the work to the reviewer.

## Task 2 · Create the reviewer agent

1. Create `.github/agents/reviewer.agent.md`.
2. Paste this and save. Its `tools` are only `read` and `search`, so it *cannot* edit files or run commands.

   ```markdown
   ---
   name: reviewer
   description: Reviews C# code and tests in this repo. Read-only.
   tools: ['read', 'search']
   ---
   You review code. You never change it.
   
   1. Read the files you are given and the code they test.
   2. Check: does each test check one behaviour? Are the edges covered (exact limits, zero,
      rounding, bad input)? Do the names say what is tested?
   3. Report each finding as a table row:
   
   | File | Line | Finding | Severity | Suggested fix |
   |---|---|---|---|---|
   
   Say "No findings" if there are none. Never edit files, run commands, commit or push.
   ```

## Task 3 · Let the test-writer work

1. In Copilot Chat, open the agent picker at the bottom of the chat box (where you choose Ask or Agent). Pick **test-writer**. If it's missing, press Ctrl+Shift+P and run **Developer: Reload Window**.
2. Type:

   ```
   Write unit tests for InvoiceCalculator.
   ```

3. Click **Allow** when it asks to run `dotnet test`.
   - **Expect:** first a list of behaviours, then tests, then a test run with **one failure**. In its report it says the code doesn't match its rule for the discount at **exactly 1,000**, and that it didn't fix the code.
4. Click **Keep** to keep the tests.

## Task 4 · Hand off to the reviewer

1. Under the test-writer's answer, click the **Review the tests** button.
   - **Expect:** the chat switches to the **reviewer**, which returns a table of findings and changes nothing.

## Task 5 · Fix the bug (Agent mode)

1. Set the picker back to **Agent** and type:

   ```
   Fix the discount bug the test-writer reported. Change only InvoiceCalculator.cs. Run the tests.
   ```

   - **Expect:** one character changes (`>` becomes `>=`) and every test passes.

## Done when

- **Terminal › Run Task › Run tests** shows `Failed: 0`, with at least one test for an order of exactly 1,000.
- You can explain why the test-writer reported the bug instead of fixing it.

## Stretch

Make the test-writer stricter: add a rule such as *"Name every test as Behaviour_under_condition"* to its file, run it again on a fresh chat, and compare.

## Stuck?

Reference files are in `solutions/lab-04` at the top of the Labs repo.
