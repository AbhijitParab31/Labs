# GitHub Copilot hands-on labs (.NET and React)

Nine short labs. Each one is a small, separate app with its own example, so you practise one Copilot building block at a time on code you can read in two minutes. All data is made up.

| Lab | Building block | Example | Stack | Time |
| --- | --- | --- | --- | --- |
| [Lab 1](lab-01-prompting/README.md) | Prompting: the five-part prompt | Shipping cost with a weekend surcharge | .NET class library | 20 min |
| [Lab 2](lab-02-instructions/README.md) | Instructions files | Meeting-room booking API | .NET minimal API | 25 min |
| [Lab 3](lab-03-prompt-files/README.md) | Prompt files | Recipe book: scale the servings | React | 25 min |
| [Lab 4](lab-04-custom-agents/README.md) | Custom agents | Invoice calculator with a hidden bug | .NET class library | 30 min |
| [Lab 5](lab-05-mcp/README.md) | MCP | Team FAQ server: add a search tool | .NET MCP server | 30 min |
| [Lab 6](lab-06-spec-first/README.md) | Spec first, test first | Expense claims: the month total is wrong | React | 30 min |
| [Lab 7](lab-07-hooks/README.md) | Hooks | A guard that blocks risky commands | .NET console app | 30 min |
| [Lab 8](lab-08-spec-new-feature/README.md) | Specs for a new feature: the four `/spec-` commands | Parking fee calculator from a request | .NET console app | 35 min |
| [Lab 9](lab-09-spec-existing-code/README.md) | Specs for existing code: pin, red, green | Library late fines: Sundays don't count | .NET console app | 35 min |

Do them in order if you can. Each lab also works on its own.

**Which labs go with which session**

- **Session 1** (Copilot building blocks): labs 1 to 6.
- **Session 2** (hooks, specs and MCP): **lab 7** (hooks), **lab 5** (MCP), **lab 8** (specs for a new feature) and **lab 9** (specs for existing code).

## Every lab works the same way

- **A goal you can check.** Labs 1, 2, 3, 5 and 7 come with *goal tests* that **fail at the start** and pass when you're done. In labs 4, 6, 8 and 9 you (and Copilot) write the tests, and the lab ends with a check you can run.
- **Exact steps.** Each lab's README says which Copilot mode to use, the prompt to paste, and what to expect.
- **No scripts.** You run everything from the VS Code menu: **Terminal › Run Task**.

## One-time setup (10 minutes)

**You need:**

- VS Code, with **GitHub Copilot Chat** signed in.
- Git.
- The **.NET 10 SDK**, for labs 1, 2, 4, 5, 7, 8 and 9.
- **Node.js 20** or newer, for labs 3 and 6.

1. **Get the labs.** In VS Code press **Ctrl+Shift+P**, type **Git: Clone**, and paste this repo's address (the green **Code** button on GitHub shows it). Pick a folder such as `C:\labs`. Click **Open** when it asks.
2. **Check your tools.** Open a terminal (**Terminal › New Terminal**) and run:

   ```
   dotnet --version
   node --version
   ```

   - **Expect:** `dotnet` starts with **10.**, and `node` is **v20** or newer.

> The labs' terminals open as **Command Prompt**, not PowerShell, because many office PCs block PowerShell scripts (including `npm`).

## Starting a lab

1. **Open only that lab's folder:** **File › Open Folder**, then pick `lab-01-prompting` (not the whole Labs folder). Each lab has its own Copilot files, and opening only the lab keeps the `solutions` folder out of Copilot's view.
2. If VS Code asks **Do you trust the authors?**, click **Yes**.
3. Open the lab's `README.md` (right-click it › **Open Preview** shows it formatted) and follow it from *Before you start*.

## Copilot basics used in every lab

- **Chat:** open it with **Ctrl+Alt+I**. The picker at the bottom of the chat box switches between **Ask** (answers, changes nothing), **Agent** (edits files and runs commands, asking first), and your custom agents.
- **Allow:** when Copilot wants to run a command or call a tool, read it, then click **Allow**.
- **Keep or Undo:** review each changed file before you keep it.
- **Restore Checkpoint:** above a chat message, this undoes Copilot's edits from that point.
- **New chat (+):** start a new chat for each task, so old context doesn't steer the new one.

## Rules for the labs

- Never paste secrets, passwords or client code into a prompt.
- Copilot drafts; you review, understand and keep or undo every change.
- Don't change a goal test to make it pass: change the code.

## Starting a lab again

In the lab's folder, open **Source Control** (Ctrl+Shift+G), point at **Changes**, click **Discard All Changes** and confirm. The lab is back to its starting state.

## Solutions

`solutions/lab-0N` holds a reference answer for each lab. Your code may differ: what counts is that the lab's check passes and you understand the change.

## If something goes wrong

| What you see | What to do |
| --- | --- |
| *npm.ps1 cannot be loaded* or *running scripts is disabled* | The terminal is PowerShell. Use **Terminal › Run Task**, or open a **Command Prompt** terminal (arrow next to **+**). |
| *NU1301* or another NuGet download error | The PC can't reach nuget.org. Ask IT for the company NuGet feed or proxy settings. |
| `npm install` fails with *ETIMEDOUT* or a certificate error | The PC can't reach the npm registry. Ask IT for the company registry or proxy settings. |
| The **Run Task** list is empty, or the prompt file or agent doesn't appear | You opened the whole Labs folder. Open the single lab folder instead, then press Ctrl+Shift+P and run **Developer: Reload Window**. |
| In lab 7 the hook doesn't block anything | Trust the folder, tick `chat.useHooks` in Settings, check the chat's **Session Target** shows **Copilot**, run **Build the guard**, then **Developer: Reload Window**. |
| In lab 8 or 9 Copilot says *Saved the plan to plan.md*, but there's no file | You typed `/plan`, which is VS Code's built-in Plan mode. Start a new chat, switch the mode under the chat box to **Interactive**, and use `/spec-plan` with the folder. |
| Tests fail with "file is being used by another process" | An API or MCP server from the lab is still running. Stop it (bin icon on its terminal, or **Stop** in `mcp.json`) and run the tests again. |
