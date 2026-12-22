// About this file: shows an amount with at most one decimal and no trailing ".0" (1.5, 2, 0.8).
export function formatAmount(amount: number): string {
  const rounded = Math.round(amount * 10) / 10;
  return String(rounded);
}
