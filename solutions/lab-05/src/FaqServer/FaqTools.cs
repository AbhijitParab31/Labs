using System.ComponentModel;
using ModelContextProtocol.Server;

namespace FaqServer;

// About this file: the tools Copilot can call through MCP.
// [McpServerToolType] marks the class; each [McpServerTool] method becomes one tool.
// The [Description] text tells Copilot what the tool does and when to use it.
[McpServerToolType]
public static class FaqTools
{
    [McpServerTool(Name = "list_topics", ReadOnly = true)]
    [Description("Lists the topics in the team FAQ, such as vpn or leave.")]
    public static IReadOnlyList<string> ListTopics() => FaqData.All.Select(e => e.Topic).ToList();

    [McpServerTool(Name = "get_answer", ReadOnly = true)]
    [Description("Returns the FAQ question and answer for one topic. Use list_topics to see the topics.")]
    public static string GetAnswer([Description("A topic from list_topics, for example vpn.")] string topic)
    {
        var entry = FaqData.All.FirstOrDefault(e => string.Equals(e.Topic, topic, StringComparison.OrdinalIgnoreCase));
        return entry is null ? $"No FAQ topic called '{topic}'." : $"{entry.Question} {entry.Answer}";
    }

    [McpServerTool(Name = "search_faq", ReadOnly = true)]
    [Description("Searches the team FAQ. Returns every entry whose question or answer contains the words, ignoring case.")]
    public static IReadOnlyList<FaqEntry> SearchFaq([Description("Words to look for, for example portal.")] string query) =>
        FaqData.All
            .Where(e => e.Question.Contains(query, StringComparison.OrdinalIgnoreCase)
                     || e.Answer.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
}
