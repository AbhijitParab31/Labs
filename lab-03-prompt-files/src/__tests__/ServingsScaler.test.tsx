// About this file: the lab's goal. This test file FAILS until src/components/ServingsScaler.tsx exists
// and works. Don't change it: build the component with your prompt file.
import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ServingsScaler } from '../components/ServingsScaler';
import { recipes } from '../data';

const pancakes = recipes[0]; // serves 2: 200 g flour, 300 ml milk, 1.5 tbsp sugar

describe('ServingsScaler', () => {
  it('starts at the recipe servings', () => {
    render(<ServingsScaler ingredients={pancakes.ingredients} baseServings={pancakes.servings} />);
    expect(screen.getByLabelText('Servings')).toHaveValue(2);
    expect(screen.getByText('200 g flour')).toBeInTheDocument();
  });

  it('scales every amount when the servings change', () => {
    render(<ServingsScaler ingredients={pancakes.ingredients} baseServings={pancakes.servings} />);
    fireEvent.change(screen.getByLabelText('Servings'), { target: { value: '4' } });
    expect(screen.getByText('400 g flour')).toBeInTheDocument();
    expect(screen.getByText('600 ml milk')).toBeInTheDocument();
    expect(screen.getByText('3 tbsp sugar')).toBeInTheDocument();
  });

  it('never goes below 1 serving', () => {
    render(<ServingsScaler ingredients={pancakes.ingredients} baseServings={pancakes.servings} />);
    fireEvent.change(screen.getByLabelText('Servings'), { target: { value: '0' } });
    expect(screen.getByText('100 g flour')).toBeInTheDocument();
    expect(screen.getByText('0.8 tbsp sugar')).toBeInTheDocument();
  });
});
