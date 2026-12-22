namespace FaqServer;

// About this file: a made-up team FAQ, kept in code so there is nothing to set up.
public sealed record FaqEntry(string Topic, string Question, string Answer);

public static class FaqData
{
    public static readonly IReadOnlyList<FaqEntry> All =
    [
        new("vpn", "How do I connect to the VPN from home?", "Open the VPN app, choose the 'Office' profile and sign in with your work account."),
        new("laptop", "Who do I contact when my laptop breaks?", "Raise a ticket in the service portal under 'Hardware'. Keep the laptop switched off."),
        new("leave", "Where do I apply for leave?", "In the HR portal, under 'My time off'. Tell your lead before you book travel."),
        new("build", "Why does my build fail with NU1301?", "The PC can't reach the NuGet feed. Check the proxy settings, or ask for the company feed."),
        new("wifi", "How do guests get Wi-Fi?", "Reception gives each guest a code that works for one day."),
    ];
}
