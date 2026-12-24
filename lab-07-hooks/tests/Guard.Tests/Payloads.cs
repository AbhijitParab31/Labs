// About this file: builds the JSON a hook receives, the way VS Code sends it, for the tests.
using System.Text.Json;
using Guard;

namespace Guard.Tests;

internal static class Payloads
{
    /// <summary>A terminal tool, with toolArgs sent as a JSON string.</summary>
    public static HookPayload Terminal(string command, string toolName = "powershell") =>
        HookPayload.Parse(JsonSerializer.Serialize(new
        {
            toolName,
            toolArgs = JsonSerializer.Serialize(new { command }),
        }));

    /// <summary>A file edit, with toolArgs sent as a JSON object.</summary>
    public static HookPayload Edit(string path, string content) =>
        HookPayload.Parse(JsonSerializer.Serialize(new
        {
            toolName = "edit",
            toolArgs = new { path, content },
        }));
}
