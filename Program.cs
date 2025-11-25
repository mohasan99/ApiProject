using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiProject
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Ensure UTF-8 encoding for console output

            Console.WriteLine("Starting API Project...");
            Console.WriteLine();

            using var httpClient = new HttpClient(); // Create HttpClient instance
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("ApiProjectApp"); // Set User-Agent header

            await ShowGithubRepos(httpClient);// Fetch and display GitHub repositories

            Console.WriteLine();
            Console.WriteLine("Press any key to close the program...");
            Console.ReadKey();
        }
        // Method to fetch and display GitHub repositories
        private static async Task ShowGithubRepos(HttpClient httpClient)
        {
            const string url = "https://api.github.com/orgs/dotnet/repos";

            try
            {
                string json = await httpClient.GetStringAsync(url); // Fetch JSON data from GitHub API

                var options = new JsonSerializerOptions 
                {
                    PropertyNameCaseInsensitive = true
                };
                // Deserialize JSON into a list of GithubRepo objects
                List<GithubRepo> repos =
                    JsonSerializer.Deserialize<List<GithubRepo>>(json, options) ?? new();

                Console.WriteLine("GitHub repositories in the 'dotnet' organisation:");
                Console.WriteLine();

                // Display details of each repository
                foreach (var repo in repos)
                {
                    Console.WriteLine($"Name:        {repo.Name}");
                    Console.WriteLine($"Description: {repo.Description}");
                    Console.WriteLine($"GitHub:      {repo.HtmlUrl}");
                    Console.WriteLine($"Homepage:    {repo.Homepage}");
                    Console.WriteLine($"Watchers:    {repo.Watchers}");
                    Console.WriteLine($"Last push:   {repo.PushedAt}");
                    Console.WriteLine(new string('-', 60));
                }
            }
            // Handle exceptions during the fetch process
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching GitHub data:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}












