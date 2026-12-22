# Lab 3 · Prompt files: turn a good prompt into a team command

**Time:** 25 minutes · **Stack:** React 19 + TypeScript + Vitest · **You practise:** writing a prompt file, `${input:...}` questions, running it as `/new-component`, reusing it

## The example

A small **recipe book** page. Each recipe card lists its ingredients for a fixed number of people. People want to change the number of servings and see the amounts change.

You won't write that prompt by hand every time. You'll save a **prompt file**: a reusable team command that creates any React component the way this repo does, with its test. Then you'll run it to build `ServingsScaler`.

The goal test `src/__tests__/ServingsScaler.test.tsx` fails until the component exists and works.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-03-prompt-files` folder.
2. **Terminal › Run Task › Install packages (first time only)**. Wait for it to finish (1 to 3 minutes).
3. **Terminal › Run Task › Run tests**.
   - **Expect:** `RecipeCard` passes (2 tests); `ServingsScaler.test.tsx` **fails** because the component doesn't exist yet. That's correct at the start.
4. Optional: **Terminal › Run Task › Start the page** opens the recipe book at http://localhost:5173.

## Task 1 · Write the prompt file

1. In the Explorer panel, click **New File** and type the path `.github/prompts/new-component.prompt.md`.
2. Paste this and save:

   ```markdown
   ---
   agent: 'agent'
   description: 'Create a React component with its test, the way this repo does it'
   ---
   Create a React component named ${input:name:MyComponent} in `src/components/`.
   
   What it does: ${input:purpose:describe what it shows and what the user can change}
   
   Follow these files:
   - [RecipeCard.tsx](../../src/components/RecipeCard.tsx) for the structure
   - [RecipeCard.test.tsx](../../src/__tests__/RecipeCard.test.tsx) for the test style
   
   Rules:
   - Function component with typed props. Text only, never dangerouslySetInnerHTML. Stable keys.
   - If a test file for this component already exists in `src/__tests__/`, make it pass and don't change it.
     Otherwise write one in the same style.
   - Do not add npm packages.
   
   Finish by running `npm test` and showing the result.
   ```

   - `agent: 'agent'` runs it in Agent mode.
   - `description` is what people see in the `/` menu.
   - Each `${input:name:default}` becomes a question, with a default answer.
   - The Markdown links attach the example files as context.

## Task 2 · Run it

1. In Copilot Chat, set the picker to **Agent**. Type `/new-component` and press Enter.
2. Answer the questions:
   - **name:** `ServingsScaler`
   - **purpose:** paste this:

     ```
     Props: ingredients (Ingredient[] from src/types.ts) and baseServings (number). Shows a number input labelled Servings that starts at baseServings and never goes below 1. Below it, a list with one item per ingredient: the amount times servings / baseServings, formatted with formatAmount from src/format.ts, then the unit, then the name, for example 400 g flour.
     ```

3. Click **Allow** when Copilot asks to run `npm test`.
   - **Expect:** Copilot creates `src/components/ServingsScaler.tsx`, sees the existing test file, and makes it pass.
4. Review the diff and click **Keep**.

## Task 3 · Use it on the page

In **Agent** mode type:

```
Use ServingsScaler in RecipeCard instead of the fixed ingredient list. Keep the RecipeCard tests passing.
```

Then **Terminal › Run Task › Start the page**. Change the servings on a card: the amounts change.

## Task 4 · Reuse the command

Run `/new-component` again:

- **name:** `ShoppingList`
- **purpose:** `Props: recipes (Recipe[]). Shows one list of every ingredient across the recipes, with amounts for the same ingredient and unit added together.`

Copilot follows the same structure and writes a new test, because the prompt file says so.

## Done when

- **Terminal › Run Task › Run tests** shows every test file passing.
- You can run `/new-component` for any new component without retyping the rules.

## Stuck?

Reference files are in `solutions/lab-03` at the top of the Labs repo.
