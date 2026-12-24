<!-- About this file: a change request to EXISTING behaviour. /spec-write turns it into as-is.md and spec.md. -->
# Request: Sundays don't count

**From:** the head librarian

The library is closed on Sundays, so nobody can return a book on a Sunday. Please stop counting Sundays as late days.

**Example:** a book due on **Friday 8 January 2027** comes back on **Monday 11 January**.
Today the app says **3 days late: Rs 15**. It should be **2 days late: Rs 10** (Saturday and Monday).

**Another one:** due **Saturday 9 January**, back **Monday 11 January**: today it says 2 days; it should be **1 day, Rs 5**.

Everything else stays as it is: Rs 5 a day, and never more than Rs 100 for one book.

**Not needed now:** public holidays.
