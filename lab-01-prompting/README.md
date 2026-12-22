# Lab 1 · Prompting: from a weak prompt to a five-part prompt

**Time:** 20 minutes · **Stack:** .NET (C# class library + xUnit) · **You practise:** Ask mode, the five-part prompt, checking with tests

## The example

A small **shipping calculator**. `Cost()` already works out what a parcel costs: a base price of 50, plus 10 for each started kilogram, doubled for express. The business now wants a **weekend surcharge**: parcels that ship on Saturday or Sunday cost 25% more.

`CostOn()` is the method you'll build with Copilot. Four goal tests in `tests/Shipping.Tests/GoalTests.cs` describe the rule. They fail until you're done.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-01-prompting` folder (not the whole Labs folder).
2. **Terminal › Run Task › Run tests**.
   - **Expect:** `Failed: 4, Passed: 3`. The 4 failures are the goal tests. That's correct at the start.

## Task 1 · Ask Copilot to explain the code (Ask mode)

1. Open `src/Shipping/ShippingCalculator.cs`.
2. In Copilot Chat, set the picker at the bottom of the chat box to **Ask**. Type:

   ```
   Explain ShippingCalculator.Cost in three bullets.
   ```

   **Expect:** base price 50, 10 per *started* kilogram (2.5 kg counts as 3), express doubles the price.

## Task 2 · Try a weak prompt (Ask mode, don't apply anything)

1. Still in **Ask**, type:

   ```
   Add a weekend surcharge.
   ```

2. Read the answer. Notice what Copilot had to **guess**: how much, which days, which method, rounding, whether to write tests. Don't apply the code.

## Task 3 · Use a five-part prompt (Agent mode)

1. Set the picker to **Agent**. Type:

   ```
   Context: #file:src/Shipping/ShippingCalculator.cs #file:tests/Shipping.Tests/GoalTests.cs
   Goal: implement CostOn: on Saturday and Sunday the price is 25% more than Cost; other days it is the same
   Limits: change only CostOn; round to 2 decimals; no new packages; don't change the tests
   Example: follow the style of Cost
   Check: list your assumptions first, then run dotnet test Shipping.slnx
   ```

2. Copilot lists its assumptions, changes `CostOn`, then asks to run the tests. Click **Allow**.
   - **Expect:** all tests pass.

## Task 4 · Check the work yourself

1. Read the change Copilot made: click the file in the chat's changed-files list and look at the diff. Click **Keep** if it's right.
2. **Terminal › Run Task › Run tests**.
   - **Expect:** `Failed: 0, Passed: 7`.

## Done when

- `Run tests` shows **Passed: 7, Failed: 0**.
- You can say which of the five parts stopped Copilot guessing in Task 3.

## Stretch (if you finish early)

In Agent mode, try the *interview me* pattern:

```
I want a public holiday surcharge too. Ask me five questions before you change anything.
```

Answer the questions, then let Copilot add it with a test.

## Stuck?

A reference answer is in `solutions/lab-01` at the top of the Labs repo. Try the lab first: the point is the prompting, not the code.
