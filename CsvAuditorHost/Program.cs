using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();
    
var key = configuration["key"]
    ?? throw new Exception("API key not found");

IChatClient chatClient = new Client(apiKey:key)
    .AsIChatClient("gemini-helium")
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

List<ChatMessage> history = 
[
    new ChatMessage(ChatRole.System, "You are a helpful assistant.")
];

var chatOptions = new ChatOptions();

while (true)
{
    Console.WriteLine("You: ");

    var message = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(message) || 
        message.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    history.Add(new ChatMessage(ChatRole.User, message));
    
    Console.WriteLine("Assistant: ");
    
    var response = "";

    await foreach (var item in chatClient.GetStreamingResponseAsync(history, chatOptions))
    {
        Console.WriteLine(item.Text);
        response += item.Text;
    }
    
    history.Add(new ChatMessage(ChatRole.Assistant, response));
}