// About this file: the "copy this" component. Typed props, text only, stable keys.
import { formatAmount } from '../format';
import type { Recipe } from '../types';

export interface RecipeCardProps {
  recipe: Recipe;
}

export function RecipeCard({ recipe }: RecipeCardProps) {
  return (
    <article className="card">
      <h2>{recipe.title}</h2>
      <p className="muted">Serves {recipe.servings}</p>
      <ul>
        {recipe.ingredients.map((ingredient) => (
          <li key={ingredient.name}>
            {formatAmount(ingredient.amount)} {ingredient.unit} {ingredient.name}
          </li>
        ))}
      </ul>
    </article>
  );
}
