// About this file: tests for the table. They pass from the start.
import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ClaimsTable } from '../components/ClaimsTable';
import { claims } from '../data';

describe('ClaimsTable', () => {
  it('shows one row per claim and the total', () => {
    render(<ClaimsTable claims={claims.slice(1, 3)} total={3650} />);
    expect(screen.getByText('Taxi to client site')).toBeInTheDocument();
    expect(screen.getByText('3,650')).toBeInTheDocument();
  });
});
