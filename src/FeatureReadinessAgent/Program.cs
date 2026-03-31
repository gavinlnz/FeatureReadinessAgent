using FeatureReadinessAgent.Agents;
using FeatureReadinessAgent.Configuration;
using FeatureReadinessAgent.Observability;
using FeatureReadinessAgent.Resilience;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Agents;

try
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("========================================");
    Console.WriteLine("   Feature Lookup Agent - Test Harness  ");
    Console.WriteLine("========================================");
    Console.ResetColor();

    // 1. Load config
    ConfigurationLoader.LoadEnv();
    var settings = ConfigurationLoader.Load();

    // 2. Configure OTel tracing
    using var tracerProvider = TelemetrySetup.ConfigureTracing(settings);

    // 3. Build kernel with Gemini
    Console.WriteLine($"Initializing with model: {settings.ModelName}");
    var kernel = Kernel.CreateBuilder()
        .AddGoogleAIGeminiChatCompletion(settings.ModelName, settings.GoogleApiKey)
        .Build();

    // 4. Create Feature Lookup Agent
    var lookupAgent = FeatureLookupAgentFactory.Create(kernel, settings.DataDirectory);
    
    // 5. Initialize Resilience
    var retryPolicy = RetryPolicies.CreateLlmRetryPolicy(new RetryConfiguration());

    // 6. Test REPL
    Console.WriteLine("Agent initialized successfully.");
    Console.WriteLine("Type a query (or 'exit' to quit):");
    Console.WriteLine("Example: 'Is PLAT-1523 ready for production?'\n");

    var chatHistory = new ChatHistory();

    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("\nYou: ");
        Console.ResetColor();
        var input = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(input)) continue;
        if (input.Trim().ToLowerInvariant() is "exit" or "quit") break;

        chatHistory.AddUserMessage(input);
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Agent: ");
        Console.ResetColor();

        try
        {
            await retryPolicy.ExecuteAsync(async () => 
            {
                await foreach (var message in lookupAgent.InvokeAsync(chatHistory))
                {
                    // In the newer Agent framework, message is an AgentResponseItem<ChatMessageContent>
                    // We extract the message for clean console printing.
                    if (message is AgentResponseItem<ChatMessageContent> agentResponse)
                    {
                        Console.WriteLine(agentResponse.Message.Content);
                    }
                    else
                    {
                        Console.WriteLine(message?.ToString() ?? string.Empty);
                    }
                }
            });
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Error]: {ex.Message}");
            Console.ResetColor();
        }
    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n[Fatal Error]: {ex.Message}");
    Console.ResetColor();
}
