// About this file: the rules about claims. claimsInMonth picks the claims of one calendar month;
// monthTotal adds up their amounts. Dates are "YYYY-MM-DD" strings, so they compare as text.
import type { Claim } from './types';

function monthRange(year: number, month: number) {
  const mm = String(month).padStart(2, '0');
  const lastDay = new Date(year, month, 0).getDate(); // day 0 of the next month = last day of this one
  return { start: `${year}-${mm}-01`, end: `${year}-${mm}-${String(lastDay).padStart(2, '0')}` };
}

export function claimsInMonth(claims: Claim[], year: number, month: number): Claim[] {
  const { start, end } = monthRange(year, month);
  return claims.filter((claim) => claim.date >= start && claim.date <= end);
}

export function monthTotal(claims: Claim[], year: number, month: number): number {
  const { start, end } = monthRange(year, month);
  return claims
    .filter((claim) => claim.date >= start && claim.date <= end)
    .reduce((sum, claim) => sum + claim.amount, 0);
}
