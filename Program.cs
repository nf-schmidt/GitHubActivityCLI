/*
 This code can do the following:
 - Accept a GitHub username as a command-line argument.
 - Connect to the GitHub API to get the user’s recent public activities.
 - Parse and display those activities in a simple, readable format.
 - Handle possible errors (like missing username or connection issues).
*/

using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: github-activity <username>");
            return;
        }

        string username = args[0];

        try
        {
            var client = new GitHubClient();
            string json = await client.GetUserEventsAsync(username);

            var parser = new ActivityParser();
            parser.DisplayUserActivity(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
