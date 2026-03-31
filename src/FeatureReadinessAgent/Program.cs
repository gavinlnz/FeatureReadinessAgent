using FeatureReadinessAgent.Configuration;
using FeatureReadinessAgent.Observability;
using FeatureReadinessAgent.Orchestration;
using Microsoft.SemanticKernel;

try
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("========================================");
    Console.WriteLine("   Feature Readiness Assessment System  ");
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

    // 4. Create Orchestrator
    var orchestrator = new AssessmentOrchestrator(kernel, settings);

    // 5. Test REPL
    Console.WriteLine("Agent initialized successfully.");
    Console.WriteLine("Type a query (or 'exit' to quit):");
    Console.WriteLine("Example: 'Is PLAT-1523 ready for production?'\n");

    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("\nYou: ");
        Console.ResetColor();
        var input = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(input)) continue;
        if (input.Trim().ToLowerInvariant() is "exit" or "quit") break;
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("System: Assessing...");
        Console.ResetColor();

        try
        {
            var state = await orchestrator.RunAssessmentAsync(input);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n--- Assessment Results ---");
            Console.ResetColor();

            if (!string.IsNullOrEmpty(state.Error))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {state.Error}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"Feature ID: {state.FeatureId}");
                Console.WriteLine($"JIRA Key: {state.FeatureKey}");
                Console.WriteLine($"Stage: {state.CurrentStage}");
                Console.WriteLine($"Target Env: {state.TargetEnvironment}");
                Console.WriteLine("\nCoordinator Response:\n");
                
                var coordinatorLog = state.ConversationLog.FirstOrDefault(l => l.StartsWith("Coordinator Agent:"));
                if (coordinatorLog != null)
                {
                    var responseText = coordinatorLog.Substring("Coordinator Agent:".Length).Trim();
                    Console.WriteLine(responseText);
                }
            }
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
