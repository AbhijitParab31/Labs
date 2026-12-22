using FaqServer;

namespace FaqServer.Tests;

// Tests for the two tools that already exist. They pass from the start.
public sealed class FaqToolsTests
{
    [Fact]
    public void List_topics_returns_every_topic()
    {
        Assert.Equal(5, FaqTools.ListTopics().Count);
    }

    [Fact]
    public void Get_answer_finds_a_topic_whatever_the_case()
    {
        Assert.Contains("VPN app", FaqTools.GetAnswer("VPN"));
    }
}
