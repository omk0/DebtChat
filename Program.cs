using DebtChat.AI;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var apiKey = configuration["GoogleAI:ApiKey"];
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key not configured.");
    return;
}

var assistant = new AssistantClient(apiKey);

await assistant.RunAsync();