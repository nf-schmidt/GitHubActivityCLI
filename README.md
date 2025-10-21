# GitHubActivityCLI

GitHub Activity CLI

This is a simple command-line interface (CLI) built with C# that fetches and displays the recent GitHub activity of any user directly in the terminal.
It demonstrates key backend development concepts such as API integration, JSON parsing, and command-line argument handling — all without external libraries.

This project is based on the GitHub User Activity project from roadmap.sh. Project URL: https://roadmap.sh/projects/github-user-activity

🚀 Features

💬 Accepts a GitHub username as a command-line argument

🌐 Fetches recent activity using the public GitHub API

📄 Displays readable summaries of events (pushes, issues, stars, etc.)

⚠️ Handles errors gracefully (invalid usernames, API failures)

🧩 Uses only built-in .NET libraries (HttpClient, System.Text.Json)

⚙️ How to Run Locally
📋 Prerequisites

.NET 8 SDK (or compatible version)

Internet connection to access the GitHub API

📖 CLI Usage
📍 Command

github-activity <username>

🧾 Example Output

- Pushed 3 commits to nf-schmidt/developer-roadmap
- Opened a new issue in nf-schmidt/developer-roadmap
- Starred nf-schmidt/developer-roadmap

🧠 Technical Details

API Endpoint: https://api.github.com/users/<username>/events

Uses HttpClient to fetch data and System.Text.Json to parse it

Handles event types such as:

PushEvent

IssuesEvent

WatchEvent

🌱 Possible Improvements

Filter by event type

Cache results to reduce API calls

Add colored terminal output

Support authentication for higher API rate limits
