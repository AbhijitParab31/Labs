# Tasks: late fines

- [x] T1 Days late and the fine, with the Rs 100 cap
  - Files: src/LibraryFines.Core/LateFines.cs, tests/LibraryFines.Tests/LateFinesTests.cs
  - Test first: on time, early, 1 day, 3 days, capped
  - Done when: dotnet test passes
- [x] T2 The console command
  - Files: src/LibraryFines.Cli/Program.cs
  - Test first: Describe says "3 days late: Rs 15"
  - Done when: `fine 2027-01-04 2027-01-07` prints 3 days late: Rs 15
