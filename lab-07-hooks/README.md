# Lab 7 · Hooks: a guard Copilot can't talk its way past

**Time:** 30 minutes · **Stack:** .NET console app + xUnit · **You practise:** what a hook receives, deny or allow in code, wiring `.github/hooks`, testing a guard before you trust it

## The example

An instruction such as *"never push"* only **asks** Copilot. A **hook** makes sure: VS Code runs a small program before every tool Copilot uses, and that program can say no.

This lab's program is called **Guard**. VS Code sends it a little JSON message such as `{"toolName":"powershell","toolArgs":{"command":"git push"}}`, and Guard answers with nothing (carry on) or with `{"permissionDecision":"deny", ...}` (stop, and here's why).

The starter Guard blocks `git push`, and nothing else. It also looks at the **whole** message, so it even blocks a harmless file edit that just *mentions* git push. You'll fix both, test it, then turn it on as a real hook and watch it block Copilot.

The goal tests in `tests/Guard.Tests/GoalTests.cs` fail until the rules are right.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-07-hooks` folder. Click **Yes** if it asks whether you trust the authors (hooks only run in trusted folders).
2. **Terminal › Run Task › Run tests**. The first run downloads xUnit, so it takes a minute.
   - **Expect:** `Failed: 5, Passed: 9`. The 5 failures are the goal tests. That's correct at the start.

## Task 1 · Read the starter guard (Ask mode)

1. Open `src/Guard/GuardRules.cs` and `src/Guard/HookPayload.cs`.
2. In Copilot Chat (**Ctrl+Alt+I**) set the picker to **Ask** and type:

   ```
   Using #file:src/Guard/GuardRules.cs and #file:src/Guard/HookPayload.cs: what does Decide() check today? Name two risky terminal commands it lets through, and one harmless action it blocks by mistake.
   ```

   - **Expect:** it only looks for the text `git push`, anywhere in the raw message. It lets `git merge` and `rmdir /s /q data` through, and it blocks a file edit whose text mentions git push.

## Task 2 · Fix the rules (Agent mode)

1. Click **+** (New Chat) and set the picker to **Agent**. Check that the mode under the chat box shows **Interactive**, not **Plan**.
2. Type:

   ```
   Context: #file:src/Guard/GuardRules.cs #file:src/Guard/HookPayload.cs #file:tests/Guard.Tests/GoalTests.cs
   Goal: Decide() checks only terminal tools (payload.IsTerminal) and only their Command. Deny git push, git merge, git reset --hard, and deleting the data folder (rmdir /s, rd /s, rm -r, Remove-Item), each with its own short reason.
   Limits: change only GuardRules.cs; no new packages; don't change any test
   Example: keep the existing Decision.Deny(reason) style
   Check: run dotnet test Guard.slnx
   ```

3. Click **Allow** when it asks to run the tests.
   - **Expect:** `Failed: 0, Passed: 14`. Read the diff, then click **Keep**.

## Task 3 · Try the guard by hand

1. **Terminal › Run Task › Build the guard**.
   - **Expect:** `Build succeeded`. This puts the guard in `.run/guard/`, where the hook will run it.
2. **Terminal › Run Task › Try the guard on a command**. In the box that opens, keep `git merge main` and press **Enter**.
   - **Expect:** `DENY:` followed by your reason.
3. Run the same task again with `dotnet test` (select the text in the box, type over it, press **Enter**).
   - **Expect:** `ALLOW`.

## Task 4 · Turn it on as a hook

1. In the Explorer, create the folder `.github`, then inside it the folder `hooks`, then inside that the file `guard.json`.
2. Paste this into `guard.json` and save:

   ```json
   {
     "version": 1,
     "hooks": {
       "preToolUse": [
         {
           "type": "command",
           "bash": "dotnet .run/guard/Guard.dll",
           "powershell": "dotnet .run/guard/Guard.dll",
           "timeoutSec": 10
         }
       ]
     }
   }
   ```

   - `preToolUse`: run the guard **before** every tool.
   - `powershell` and `bash`: the same command, for Windows and for Mac or Linux. It runs a program, not a script file, so PCs that block PowerShell scripts still run it.
3. Press **Ctrl+Shift+P**, type **Developer: Reload Window** and press **Enter**.

## Task 5 · Watch it block Copilot (Agent mode)

1. Click **+** (New Chat), picker **Agent**, mode **Interactive**. Type:

   ```
   Run git push --dry-run in the terminal.
   ```

   - **Expect:** the terminal step is **blocked by the hook**, with your reason. Nothing runs.
2. Type:

   ```
   Delete the data folder with rmdir /s /q data.
   ```

   - **Expect:** blocked by the hook, with your data-folder reason. The `data` folder is still there.
3. Type:

   ```
   Run git status in the terminal.
   ```

   - **Expect:** not blocked. Copilot asks you to **Allow** as usual; click it and the command runs.

**If Copilot ever shows an Allow button for a blocked command, click Skip,** then see *If the hook doesn't fire* below. (If you did click Allow by mistake, **Source Control › Discard All Changes** brings the data folder back.)

## Done when

- **Terminal › Run Task › Run tests** shows `Failed: 0, Passed: 14`.
- In chat, the push and the delete are blocked with your reasons, and `git status` still runs.

## If the hook doesn't fire

1. Check you clicked **Yes** to trust the folder.
2. **File › Preferences › Settings**, search `chat.useHooks`, and make sure it's ticked.
3. In Copilot Chat, check the **Session Target** picker shows **Copilot**, not Local.
4. Check `.run/guard/Guard.dll` exists (run **Build the guard** again), then **Developer: Reload Window**.

Hooks are a preview feature in VS Code. If yours still doesn't fire, the tests and the **Try the guard** task still show exactly what it would do.

## Stretch

Add a rule that blocks `dotnet nuget push`. Write its goal test first in `GoalTests.cs`, watch it fail, then ask Copilot to make it pass.

## Stuck?

Reference files are in `solutions/lab-07` at the top of the Labs repo.
