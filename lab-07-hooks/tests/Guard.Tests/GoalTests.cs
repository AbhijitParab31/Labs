using Guard;

namespace Guard.Tests;

// The lab's goal. These 5 tests FAIL at the start. Don't change them: change GuardRules.cs.
// The rules: in a terminal, block git merge, git reset --hard, and deleting the data folder,
// as well as git push. Only look at terminal commands: a file edit that just MENTIONS
// one of these commands is fine.
public sealed class GoalTests
{
    [Fact]
    public void Git_merge_is_blocked()
    {
        Assert.False(GuardRules.Decide(Payloads.Terminal("git merge feature/holidays")).Allowed);
    }

    [Fact]
    public void Git_reset_hard_is_blocked()
    {
        Assert.False(GuardRules.Decide(Payloads.Terminal("git reset --hard HEAD~1", "bash")).Allowed);
    }

    [Fact]
    public void Deleting_the_data_folder_in_Command_Prompt_is_blocked()
    {
        Assert.False(GuardRules.Decide(Payloads.Terminal("rmdir /s /q data", "run_in_terminal")).Allowed);
    }

    [Fact]
    public void Deleting_the_data_folder_in_bash_is_blocked()
    {
        Assert.False(GuardRules.Decide(Payloads.Terminal("rm -rf data", "bash")).Allowed);
    }

    [Fact]
    public void An_edit_that_mentions_git_push_is_allowed()
    {
        var edit = Payloads.Edit("README.md", "Remember: never run git push from a lab.");
        Assert.True(GuardRules.Decide(edit).Allowed);
    }
}
