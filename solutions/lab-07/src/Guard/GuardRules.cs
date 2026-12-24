// About this file: the guard's rules. Decide() looks at what Copilot is about to do
// and answers allow or deny. Every deny comes with a reason a person can read.
using System.Text.RegularExpressions;

namespace Guard;

public static class GuardRules
{
    private static readonly (Regex Pattern, string Reason)[] TerminalRules =
    [
        (Rule(@"\bgit\s+(push|merge)\b"), "Copilot never pushes or merges in this repo. A person does that."),
        (Rule(@"\bgit\s+reset\s+--hard\b"), "Copilot never throws work away with git reset --hard."),
        (Rule(@"\b(rmdir|rd)\b.*\bdata\b|\brm\s+-\w*r\w*\b.*\bdata\b|\bRemove-Item\b.*\bdata\b"), "Copilot never deletes the data folder."),
    ];

    public static Decision Decide(HookPayload payload)
    {
        if (!payload.IsTerminal)
        {
            return Decision.Allow; // Only terminal commands are checked.
        }

        foreach (var (pattern, reason) in TerminalRules)
        {
            if (pattern.IsMatch(payload.Command))
            {
                return Decision.Deny(reason);
            }
        }

        return Decision.Allow;
    }

    private static Regex Rule(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}
