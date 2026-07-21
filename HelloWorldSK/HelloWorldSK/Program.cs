
using HelloWorldSK;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

var modelId = "gpt-5.6";

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? throw new InvalidCastException("OPENAI_API_KEY environment variable not set");

var builder = Kernel.CreateBuilder().AddOpenAIChatCompletion(modelId,apiKey);

Kernel kernel = builder.Build();
var chatCompleteService = kernel.GetRequiredService<IChatCompletionService>();

kernel.Plugins.AddFromType<LightsPlugin>("Lights");

//Enable planning
OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

var history = new ChatHistory();
string? userInput;
do
{
    Console.Write("User >");
    userInput=Console.ReadLine();

    history.AddUserMessage(userInput);


    //Get Response from API
    var results = await chatCompleteService.GetChatMessageContentsAsync(
     history,
     executionSettings: openAIPromptExecutionSettings,
     kernel: kernel);

    var message = results.FirstOrDefault();

    if (message != null)
    {
        Console.WriteLine("Assistant > " + message.Content);

        history.AddMessage(message.Role, message.Content ?? string.Empty);
    }

} while (userInput is not null);


