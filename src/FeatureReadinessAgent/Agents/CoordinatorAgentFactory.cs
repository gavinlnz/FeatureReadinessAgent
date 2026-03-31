using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Connectors.Google;

namespace FeatureReadinessAgent.Agents;

/// <summary>
/// Factory for creating the Coordinator Agent.
/// </summary>
public static class CoordinatorAgentFactory
{
    public static ChatCompletionAgent Create(Kernel kernel)
    {
        // Clone kernel for agent-specific plugin isolation
        Kernel agentKernel = kernel.Clone();

        // Load system prompt and decision framework
        string promptPath = Path.Combine(AppContext.BaseDirectory, "Agents", "Prompts", "COORDINATOR_SYSTEM.md");
        string frameworkPath = Path.Combine(AppContext.BaseDirectory, "Agents", "Prompts", "DECISION_FRAMEWORK.md");
        
        string systemPrompt = File.Exists(promptPath) 
            ? File.ReadAllText(promptPath) 
            : "You are the Coordinator Agent. You make deployment decisions.";
            
        string decisionFramework = File.Exists(frameworkPath)
            ? File.ReadAllText(frameworkPath)
            : "Decision framework missing.";

        string combinedPrompt = $"{systemPrompt}\n\n# DECISION FRAMEWORK\n{decisionFramework}";

        return new ChatCompletionAgent
        {
            Name = "CoordinatorAgent",
            Description = "Decision-making supervisor that synthesises specialist findings into deployment readiness decisions",
            Instructions = combinedPrompt,
            Kernel = agentKernel,
            Arguments = new KernelArguments(
                new GeminiPromptExecutionSettings
                {
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                })
        };
    }
}
