## ApiProject -  Consume a Web API

This is a .NET console application that reads data from GitHub's public REST API and prints selected information to the console.

## Functionality
The application sends an HTTP GET request to:
- `https://api.github.com/orgs/dotnet/repos`

- The JSON response is deserialized into the C# class `GithubRepo` using `System.Text.Json.JsonSerializer`.

- For each repository in the `dotnet` organization, the program prints:
  - `name`
  - `description`
  - `html_url`
  - `homepage`
  - `watchers`
  - `pushed_at`

- The output is formatted so the information is easy to read in the console.

## Implementation Details
- Project type: .NET Console App (C#)
- HTTP requests are made with `HttpClient`.
- JSON is deserialized with `System.Text.Json.JsonSerializer`.
- The attribute `[JsonPropertyName]` is used to map JSON field names (for example `name`, `html_url`, `pushed_at`) to C# properties `Name`, `HtmlUrl`, `PushedAt`.
- Basic error handling with `try/catch` – if the API call fails, an error message is written to the console.

## How to Run
- Open the solution in Visual Studio.
- Build the project.
- Run the application with `Ctrl + F5` (Run without debugging).
- The program will fetch repository data from GitHub and display the selected fields in the console.
- Press any key to close the console window.
