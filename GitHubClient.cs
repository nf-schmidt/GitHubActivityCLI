/*
 This code defines a GitHubClient class that can do the following:
 - Make HTTP requests to the GitHub API to fetch a user’s public events.
 - Set a User-Agent header required by the GitHub API.
 - Handle unsuccessful HTTP responses by throwing an exception with the status code.
 - Return the API response as a raw JSON string.
 - Demonstrate async/await usage for asynchronous network calls in C#.
*/

using System;
using System.Net.Http;
using System.Threading.Tasks;

public class GitHubClient
{
    private static readonly HttpClient client = new HttpClient();

    public async Task<string> GetUserEventsAsync(string username)
    {
        client.DefaultRequestHeaders.UserAgent.ParseAdd("C# App");

        string url = $"https://api.github.com/users/{username}/events";
        HttpResponseMessage response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Failed to fetch data. Status: {response.StatusCode}");
        }

        return await response.Content.ReadAsStringAsync();
    }
}
