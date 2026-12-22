// Written test first for specs/month-total. It failed until monthTotal was fixed.
import { describe, expect, it } from 'vitest';
import { monthTotal } from '../claims';
import { claims } from '../data';

describe('monthTotal at the edges of the month', () => {
  it('includes a claim on the last day of the month', () => {
    expect(monthTotal(claims.filter((c) => c.date === '2026-03-31'), 2026, 3)).toBe(800);
  });

  it('leaves out a claim on the first day of the next month', () => {
    expect(monthTotal(claims.filter((c) => c.date === '2026-04-01'), 2026, 3)).toBe(0);
  });

  it('totals March 2026 at 5,700', () => {
    expect(monthTotal(claims, 2026, 3)).toBe(5700);
  });
});
