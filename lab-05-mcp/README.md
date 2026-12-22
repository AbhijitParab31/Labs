# Lab 5 · MCP: give Copilot tools, then build one

**Time:** 30 minutes · **Stack:** .NET (C# MCP server with the official SDK) + xUnit · **You practise:** `mcp.json`, starting servers, approving tool calls, writing an MCP tool in C#

## The example

A small **team FAQ** as an MCP server. It already has two tools: `list_topics` and `get_answer`. People don't know the topics, though: they want to **search**. You'll add a `search_faq` tool with Copilot, then use it from chat.

You'll also connect Microsoft's documentation server, so Copilot can look up current .NET docs instead of answering from memory.

The goal tests in `tests/FaqServer.Tests/GoalTests.cs` fail until `search_faq` exists.

## Before you start

1. In VS Code: **File › Open Folder**, then pick this `lab-05-mcp` folder.
2. **Terminal › Run Task › Run tests**. The first run downloads the MCP package, so it takes a minute.
   - **Expect:** `Failed: 3, Passed: 2`. The 3 failures are goal tests. That's correct at the start.

## Task 1 · Start your FAQ server and use it (Agent mode)

1. Open `.vscode/mcp.json`. Above `"faq"` VS Code shows a small **Start** link. Click it.
   - **Expect:** after a few seconds it shows **Running** and **2 tools**.
2. In Copilot Chat, set the picker to **Agent** and type:

   ```
   Using the faq tools, what topics are in the team FAQ, and what does it say about leave?
   ```

3. Copilot asks before each tool call. Read what it will call and with what input, then click **Allow**.
   - **Expect:** the five topics, then the leave answer (the HR portal).

## Task 2 · Connect Microsoft Learn (documentation)

1. In `.vscode/mcp.json`, add a second server so the file reads:

   ```json
   {
     "servers": {
       "faq": {
         "type": "stdio",
         "command": "dotnet",
         "args": ["run", "--project", "${workspaceFolder}/src/FaqServer", "--property:OutDir=../../.run/faq/"]
       },
       "microsoft-learn": {
         "type": "http",
         "url": "https://learn.microsoft.com/api/mcp"
       }
     }
   }
   ```

2. Save, then click **Start** above `"microsoft-learn"`.
3. In **Agent** mode ask:

   ```
   Using Microsoft Learn, how do I build an MCP server in C#? Three short steps, each with a link.
   ```

   - **Expect:** Copilot calls the Microsoft Learn tools (click **Allow**) and answers with learn.microsoft.com links.

If the office network blocks Microsoft Learn, skip this task.

## Task 3 · Build the search_faq tool (Agent mode)

1. Click **Stop** above `"faq"` in `mcp.json`. A running server locks its files, so stop it before changing its code.
2. In **Agent** mode type:

   ```
   Context: #file:src/FaqServer/FaqTools.cs #file:tests/FaqServer.Tests/GoalTests.cs
   Goal: add a search_faq tool: SearchFaq(string query) returns every FAQ entry whose question or answer contains the query, ignoring case
   Limits: read-only tool; change only FaqTools.cs; no new packages; don't change the tests
   Example: follow get_answer, including its Description attributes
   Check: run dotnet test Faq.slnx
   ```

3. Click **Allow** to run the tests.
   - **Expect:** all tests pass. Review the diff and click **Keep**.

## Task 4 · Use the new tool

1. In `mcp.json`, click **Start** above `"faq"`.
   - **Expect:** **3 tools** now.
2. In **Agent** mode ask:

   ```
   Search the team FAQ for "portal". Which questions mention it?
   ```

   - **Expect:** Copilot calls `search_faq` and lists the laptop and leave questions.

## Done when

- **Terminal › Run Task › Run tests** shows `Failed: 0, Passed: 5`.
- Copilot uses `search_faq` when you ask it to search.

## Stretch

Rewrite the `[Description]` of `search_faq` to be vague (for example `"Does things"`), restart the server and ask again. Notice Copilot stops picking the tool: descriptions are how it chooses.

## Stuck?

Reference files are in `solutions/lab-05` at the top of the Labs repo.
