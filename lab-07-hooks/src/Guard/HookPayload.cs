// About this file: reads what a preToolUse hook receives: the tool's name (toolName) and its
// arguments (toolArgs). toolArgs can arrive as a JSON object or as a JSON string, so both are handled.
// For a terminal tool, the command Copilot wants to run is in toolArgs.command.
using System.Text.Json;

namespace Guard;

public sealed record HookPayload(string ToolName, string Command, string Raw)
{
    private static readonly string[] TerminalWords = ["bash", "powershell", "shell", "terminal", "execute"];

    /// <summary>True when the tool runs a command in a terminal (bash, powershell, run_in_terminal...).</summary>
    public bool IsTerminal => TerminalWords.Any(word => ToolName.Contains(word, StringComparison.OrdinalIgnoreCase));

    public static HookPayload Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var toolName = Text(root, "toolName") ?? Text(root, "tool_name") ?? "";
        var command = "";

        if (root.ValueKind == JsonValueKind.Object &&
            (root.TryGetProperty("toolArgs", out var args) || root.TryGetProperty("tool_input", out args)))
        {
            command = args.ValueKind switch
            {
                JsonValueKind.Object => Text(args, "command") ?? "",
                JsonValueKind.String => CommandFromString(args.GetString() ?? ""),
                _ => "",
            };
        }

        return new HookPayload(toolName, command, json);
    }

    private static string CommandFromString(string value)
    {
        try
        {
            using var inner = JsonDocument.Parse(value);
            return Text(inner.RootElement, "command") ?? "";
        }
        catch (JsonException)
        {
            return value; // A plain command string.
        }
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
