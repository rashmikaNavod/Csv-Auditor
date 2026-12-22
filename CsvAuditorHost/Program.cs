using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();
    
var key = configuration["key"]
    ?? throw new Exception("API key not found");

const string model = "gemini-helium";

var client = new Client(apiKey: key);

string? previousId = null;

while (true)
{
    Console.Write("You: ");

    string? message = Console.ReadLine();

    if (message == "exit" || message == null)
        break;

    if (string.IsNullOrWhiteSpace(message))
        continue;

    var response = await client.Interactions.CreateAsync(
        new CreateModelInteraction
        {
            Model = model,
            Input = InteractionsInput.CreateStr(message),
            PreviousInteractionId = previousId
        });

    previousId = response.Interaction?.Id;

    Console.WriteLine(
        $"Gemini: {response.Interaction?.OutputText}"
    );
}