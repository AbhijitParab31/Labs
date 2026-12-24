// About this file: the guard's rules. Decide() looks at what Copilot is about to do
// and answers allow or deny. Every deny comes with a reason a person can read.
namespace Guard;

public static class GuardRules
{
    public static Decision Decide(HookPayload payload)
    {
        if (payload.Raw.Contains("git push", StringComparison.OrdinalIgnoreCase))
        {
            return Decision.Deny("Copilot never pushes in this repo. A person does that.");
        }

        return Decision.Allow;
    }
}
