// About this file: the data shapes used by the page. All recipes are made up.
export interface Ingredient {
  name: string;
  amount: number;
  unit: string; // for example "g", "ml", "tbsp"
}

export interface Recipe {
  id: string;
  title: string;
  servings: number; // the amounts below are for this many people
  ingredients: Ingredient[];
}
