using Guard;

namespace Guard.Tests;

// What the starter guard already does. These pass at the start and must keep passing.
public sealed class GuardTests
{
    [Fact]
    public void Git_push_is_blocked()
    {
        Assert.False(GuardRules.Decide(Payloads.Terminal("git push origin main")).Allowed);
    }

    [Fact]
    public void Dotnet_test_is_allowed()
    {
        Assert.True(GuardRules.Decide(Payloads.Terminal("dotnet test Guard.slnx")).Allowed);
    }

    [Fact]
    public void Git_status_is_allowed()
    {
        Assert.True(GuardRules.Decide(Payloads.Terminal("git status", "bash")).Allowed);
    }

    [Fact]
    public void Every_deny_has_a_reason()
    {
        var decision = GuardRules.Decide(Payloads.Terminal("git push"));
        Assert.True(decision.Reason.Length > 10);
    }

    [Fact]
    public void Deny_prints_the_json_a_hook_needs()
    {
        var json = Decision.Deny("No.").ToHookJson();
        Assert.Contains("\"permissionDecision\":\"deny\"", json);
        Assert.Contains("\"permissionDecisionReason\":\"No.\"", json);
    }

    [Fact]
    public void Payload_reads_the_command_from_string_args()
    {
        Assert.Equal("git status", Payloads.Terminal("git status").Command);
    }

    [Fact]
    public void Payload_reads_the_command_from_object_args()
    {
        var payload = HookPayload.Parse("""{"toolName":"bash","toolArgs":{"command":"ls -la"}}""");
        Assert.Equal("ls -la", payload.Command);
    }

    [Fact]
    public void Terminal_tools_are_recognised()
    {
        Assert.True(Payloads.Terminal("dir", "run_in_terminal").IsTerminal);
        Assert.True(Payloads.Terminal("ls", "bash").IsTerminal);
    }

    [Fact]
    public void An_edit_is_not_a_terminal_tool()
    {
        Assert.False(Payloads.Edit("README.md", "Hello").IsTerminal);
    }
}
