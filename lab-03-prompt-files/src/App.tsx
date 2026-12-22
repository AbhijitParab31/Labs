// About this file: the page. It shows one card per recipe.
import { RecipeCard } from './components/RecipeCard';
import { recipes } from './data';

export function App() {
  return (
    <main>
      <h1>Recipe book</h1>
      {recipes.map((recipe) => (
        <RecipeCard key={recipe.id} recipe={recipe} />
      ))}
    </main>
  );
}
