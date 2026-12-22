// Shows a recipe's ingredients for any number of servings.
import { useState } from 'react';
import { formatAmount } from '../format';
import type { Ingredient } from '../types';

export interface ServingsScalerProps {
  ingredients: Ingredient[];
  baseServings: number;
}

export function ServingsScaler({ ingredients, baseServings }: ServingsScalerProps) {
  const [servings, setServings] = useState(baseServings);
  const factor = servings / baseServings;

  return (
    <div>
      <label>
        Servings
        <input
          type="number"
          min={1}
          value={servings}
          onChange={(event) => setServings(Math.max(1, Number(event.target.value) || 1))}
        />
      </label>
      <ul>
        {ingredients.map((ingredient) => (
          <li key={ingredient.name}>
            {formatAmount(ingredient.amount * factor)} {ingredient.unit} {ingredient.name}
          </li>
        ))}
      </ul>
    </div>
  );
}
