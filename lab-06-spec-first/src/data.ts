import type { Claim } from './types';

// About this file: sample expense claims, kept in code so there is no API to run.
export const claims: Claim[] = [
  { id: 1, date: '2026-02-28', description: 'Parking', amount: 150 },
  { id: 2, date: '2026-03-02', description: 'Taxi to client site', amount: 450 },
  { id: 3, date: '2026-03-09', description: 'Hotel, one night', amount: 3200 },
  { id: 4, date: '2026-03-15', description: 'Team lunch', amount: 1250 },
  { id: 5, date: '2026-03-31', description: 'Train ticket', amount: 800 },
  { id: 6, date: '2026-04-01', description: 'Taxi to airport', amount: 300 },
];
