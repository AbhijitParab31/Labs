import type { Recipe } from './types';

// About this file: the sample recipes the page shows. Kept in code, so there is no API to run.
export const recipes: Recipe[] = [
  {
    id: 'pancakes',
    title: 'Pancakes',
    servings: 2,
    ingredients: [
      { name: 'flour', amount: 200, unit: 'g' },
      { name: 'milk', amount: 300, unit: 'ml' },
      { name: 'sugar', amount: 1.5, unit: 'tbsp' },
    ],
  },
  {
    id: 'tomato-soup',
    title: 'Tomato soup',
    servings: 4,
    ingredients: [
      { name: 'tomatoes', amount: 800, unit: 'g' },
      { name: 'stock', amount: 500, unit: 'ml' },
      { name: 'olive oil', amount: 2, unit: 'tbsp' },
    ],
  },
];
