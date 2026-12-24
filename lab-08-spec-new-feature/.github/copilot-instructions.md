<!-- About this file: lab-wide instructions. Copilot adds them to every chat request in this folder. -->
# Copilot instructions

- A small .NET 10 console app: the fee rules in `src/ParkingFees.Core`, the console app in `src/ParkingFees.Cli`,
  xUnit tests in `tests/ParkingFees.Tests`. All names and numbers are made up.
- The fee rules live in one class in `ParkingFees.Core`. The console app only reads the input and prints.
- Changes that are more than a one-line fix start with a spec in `specs/` (see `specs/README.md`).
- Specs, plans and task lists are project files in `specs/`, never only chat text or session memory.
  Use the four `/spec-...` prompt files, not the built-in Plan mode (`/plan`).
- Every change comes with tests. Run `dotnet test` in this folder.
- Keep changes small. No new NuGet packages. No secrets in code, settings or prompts.
- Never commit, push or merge. A person reviews every change.
