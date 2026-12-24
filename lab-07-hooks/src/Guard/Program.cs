// About this file: the hook's entry point. VS Code runs it before every tool Copilot uses
// and sends a small JSON description of that tool on stdin. If the answer is no, it prints
// {"permissionDecision":"deny", ...} on stdout. If it prints nothing, Copilot carries on.
// Try it yourself: dotnet .run/guard/Guard.dll --try "git merge main"
using System.Text.Json;
using Guard;

var trying = args.Length == 2 && args[0] == "--try";
var json = trying
    ? JsonSerializer.Serialize(new { toolName = "powershell", toolArgs = new { command = args[1] } })
    : Console.In.ReadToEnd();

Decision decision;
try
{
    decision = GuardRules.Decide(HookPayload.Parse(json));
}
catch (JsonException)
{
    return 0; // Not JSON we understand: make no decision.
}

if (trying)
{
    Console.WriteLine(decision.Allowed ? "ALLOW" : $"DENY: {decision.Reason}");
}
else if (!decision.Allowed)
{
    Console.WriteLine(decision.ToHookJson());
}

return 0;
