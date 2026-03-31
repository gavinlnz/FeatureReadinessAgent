using FeatureReadinessAgent.Configuration;
using FeatureReadinessAgent.Orchestration;
using Microsoft.SemanticKernel;
using Xunit;

namespace FeatureReadinessAgent.Tests.Orchestration;

public class AssessmentOrchestratorIntegrationTests
{
    private static bool HasApiKey() => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_API_KEY"));

    [Fact]
    [Trait("Category", "Integration")]
    public async Task FullPipeline_HappyPath()
    {
        if (!HasApiKey()) return; // Skip test gracefully if no API key

        var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY")!;
        var modelName = Environment.GetEnvironmentVariable("MODEL_NAME") ?? "gemini-2.0-flash";
        
        var dataDir = Environment.GetEnvironmentVariable("DATA_DIRECTORY") ?? Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "data", "incoming");
        
        var settings = new AppSettings 
        { 
            GoogleApiKey = apiKey,
            ModelName = modelName,
            DataDirectory = dataDir,
            Temperature = 0.0
        };

        var kernel = Kernel.CreateBuilder()
            .AddGoogleAIGeminiChatCompletion(settings.ModelName, settings.GoogleApiKey)
            .Build();

        var orchestrator = new AssessmentOrchestrator(kernel, settings);

        // Act
        var state = await orchestrator.RunAssessmentAsync("Is PLAT-1523 ready for production?");

        // Assert
        Assert.Null(state.Error);
        Assert.Equal("PLAT-1523", state.FeatureKey);
        
        // Ensure Coordinator responded
        Assert.Contains(state.ConversationLog, log => log.StartsWith("Coordinator Agent:"));
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ErrorPath_UnknownFeature()
    {
        if (!HasApiKey()) return;

        var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY")!;
        var modelName = Environment.GetEnvironmentVariable("MODEL_NAME") ?? "gemini-2.0-flash";
        
        var dataDir = Environment.GetEnvironmentVariable("DATA_DIRECTORY") ?? Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "data", "incoming");
        
        var settings = new AppSettings 
        { 
            GoogleApiKey = apiKey,
            ModelName = modelName,
            DataDirectory = dataDir,
            Temperature = 0.0
        };

        var kernel = Kernel.CreateBuilder()
            .AddGoogleAIGeminiChatCompletion(settings.ModelName, settings.GoogleApiKey)
            .Build();

        var orchestrator = new AssessmentOrchestrator(kernel, settings);

        // Act
        var state = await orchestrator.RunAssessmentAsync("Is feature XYZ ready?");

        // Assert
        Assert.NotNull(state.Error);
        Assert.Null(state.FeatureKey);
        
        // Ensure Coordinator did not respond (pipeline stopped early)
        Assert.DoesNotContain(state.ConversationLog, log => log.StartsWith("Coordinator Agent:"));
    }
}
