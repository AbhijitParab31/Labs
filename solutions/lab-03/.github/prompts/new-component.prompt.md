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
