// About this file: tests for the claim rules. They pass from the start.
import { describe, expect, it } from 'vitest';
import { claimsInMonth, monthTotal } from '../claims';
import { claims } from '../data';

describe('claimsInMonth', () => {
  it('picks every claim of the month, first and last day included', () => {
    expect(claimsInMonth(claims, 2026, 3).map((c) => c.id)).toEqual([2, 3, 4, 5]);
  });
});

describe('monthTotal', () => {
  it('adds up claims in the middle of the month', () => {
    const midMonth = claims.filter((c) => c.id === 3 || c.id === 4);
    expect(monthTotal(midMonth, 2026, 3)).toBe(4450);
  });

  it('leaves out other months', () => {
    expect(monthTotal(claims.filter((c) => c.id === 1 || c.id === 6), 2026, 3)).toBe(0);
  });
});
