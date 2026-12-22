// About this file: the page. It shows March 2026's claims and their total.
import { claimsInMonth, monthTotal } from './claims';
import { ClaimsTable } from './components/ClaimsTable';
import { claims } from './data';

const year = 2026;
const month = 3;

export function App() {
  return (
    <main>
      <h1>Expense claims · March 2026</h1>
      <ClaimsTable claims={claimsInMonth(claims, year, month)} total={monthTotal(claims, year, month)} />
    </main>
  );
}
