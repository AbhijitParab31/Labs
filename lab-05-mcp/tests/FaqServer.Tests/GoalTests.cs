using System.Reflection;
using System.Text.Json;
using FaqServer;

namespace FaqServer.Tests;

// The lab's goal. These 3 tests FAIL until FaqTools has a search_faq tool:
// a public static method SearchFaq(string query) marked [McpServerTool(Name = "search_faq")]
// that returns every FAQ entry whose question or answer contains the query, ignoring case.
// The tests find the method by name, so the project builds before you add it. Don't change them.
public sealed class GoalTests
{
    private static MethodInfo Search()
    {
        var method = typeof(FaqTools).GetMethod("SearchFaq", BindingFlags.Public | BindingFlags.Static, [typeof(string)]);
        Assert.True(method is not null, "Add a public static SearchFaq(string query) method to FaqTools.");
        return method!;
    }

    private static string Run(string query) => JsonSerializer.Serialize(Search().Invoke(null, [query]));

    [Fact]
    public void Search_finds_text_in_the_answers()
    {
        Assert.Contains("NuGet feed", Run("proxy"));
    }

    [Fact]
    public void Search_ignores_case_and_skips_entries_that_do_not_match()
    {
        var result = Run("PORTAL");
        Assert.Contains("service portal", result);
        Assert.Contains("HR portal", result);
        Assert.DoesNotContain("VPN app", result);
    }

    [Fact]
    public void Search_is_published_as_an_mcp_tool_named_search_faq()
    {
        var attribute = Search().GetCustomAttributes().FirstOrDefault(a => a.GetType().Name == "McpServerToolAttribute");
        Assert.True(attribute is not null, "Mark SearchFaq with [McpServerTool(Name = \"search_faq\")].");
        Assert.Equal("search_faq", attribute!.GetType().GetProperty("Name")!.GetValue(attribute));
    }
}
