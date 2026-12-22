// About this file: the table of one month's claims, with the month's total underneath.
import { formatAmount } from '../format';
import type { Claim } from '../types';

export interface ClaimsTableProps {
  claims: Claim[];
  total: number;
}

export function ClaimsTable({ claims, total }: ClaimsTableProps) {
  return (
    <table>
      <thead>
        <tr>
          <th scope="col">Date</th>
          <th scope="col">Description</th>
          <th scope="col">Amount</th>
        </tr>
      </thead>
      <tbody>
        {claims.map((claim) => (
          <tr key={claim.id}>
            <td>{claim.date}</td>
            <td>{claim.description}</td>
            <td>{formatAmount(claim.amount)}</td>
          </tr>
        ))}
      </tbody>
      <tfoot>
        <tr>
          <th scope="row" colSpan={2}>Total</th>
          <td>{formatAmount(total)}</td>
        </tr>
      </tfoot>
    </table>
  );
}
