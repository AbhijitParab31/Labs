// About this file: tests for RecipeCard, in the style the team uses. They pass from the start.
import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { RecipeCard } from '../components/RecipeCard';
import { recipes } from '../data';

describe('RecipeCard', () => {
  it('shows the title and the number of servings', () => {
    render(<RecipeCard recipe={recipes[0]} />);
    expect(screen.getByRole('heading', { name: 'Pancakes' })).toBeInTheDocument();
    expect(screen.getByText('Serves 2')).toBeInTheDocument();
  });

  it('shows each ingredient with its amount and unit', () => {
    render(<RecipeCard recipe={recipes[0]} />);
    expect(screen.getByText('200 g flour')).toBeInTheDocument();
    expect(screen.getByText('1.5 tbsp sugar')).toBeInTheDocument();
  });
});
