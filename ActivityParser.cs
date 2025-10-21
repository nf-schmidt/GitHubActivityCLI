/*
 This code defines an ActivityParser class that can do the following:
 - Parse a JSON string containing GitHub user events.
 - Identify different types of events such as PushEvent, IssuesEvent, and WatchEvent.
 - Extract relevant details, like repository name and commit count.
 - Display a readable summary of the user’s activities in the console.
 - Demonstrate working with System.Text.Json for parsing JSON in C#.
*/

using System;
using System.Text.Json;

public class ActivityParser
{
    public void DisplayUserActivity(string json)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        var events = doc.RootElement.EnumerateArray();

        foreach (var e in events)
        {
            string? type = e.GetProperty("type").GetString();
            string? repo = e.TryGetProperty("repo", out var repoProp)
                ? repoProp.GetProperty("name").GetString()
                : "Unknown Repository";

            if (type == "PushEvent")
            {
                int commitCount = 0;
                if (e.TryGetProperty("payload", out var payload) &&
                    payload.TryGetProperty("commits", out var commits))
                {
                    commitCount = commits.GetArrayLength();
                }
                if (commitCount > 0)
                { Console.WriteLine($"- Pushed {commitCount} commits to {repo}"); }

            }
            else if (type == "IssuesEvent")
            {
                Console.WriteLine($"- Opened a new issue in {repo}");
            }
            else if (type == "WatchEvent")
            {
                Console.WriteLine($"- Starred {repo}");
            }
        }
    }
}
