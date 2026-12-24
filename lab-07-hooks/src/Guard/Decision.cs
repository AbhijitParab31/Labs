// About this file: the guard's answer. Allowed, or denied with a reason a person can read.
using System.Text.Json;

namespace Guard;

public sealed record Decision(bool Allowed, string Reason)
{
    public static Decision Allow { get; } = new(true, "");

    public static Decision Deny(string reason) => new(false, reason);

    /// <summary>The JSON a preToolUse hook prints to stop a tool.</summary>
    public string ToHookJson() =>
        JsonSerializer.Serialize(new { permissionDecision = "deny", permissionDecisionReason = Reason });
}
