using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Connectors.Google;
using FeatureReadinessAgent.Plugins;

namespace FeatureReadinessAgent.Agents;

/// <summary>
/// Factory for creating the Feature Lookup mini-agent.
/// </summary>
public static class FeatureLookupAgentFactory
{
    public static ChatCompletionAgent Create(Kernel kernel, string dataDirectory)
    {
        // Clone kernel for agent-specific plugin isolation
        Kernel agentKernel = kernel.Clone();

        // Register feature lookup tools
        var plugin = new FeatureLookupPlugin(dataDirectory);
        agentKernel.Plugins.AddFromObject(plugin, "FeatureLookup");

        // Load system prompt from embedded markdown file
        string promptPath = Path.Combine(AppContext.BaseDirectory, "Agents", "Prompts", "FEATURE_LOOKUP_SYSTEM.md");
        string systemPrompt;
        if (File.Exists(promptPath))
        {
            systemPrompt = File.ReadAllText(promptPath);
        }
        else
        {
            // Fallback if the file isn't copied to the output directory properly
            systemPrompt = "You are a Feature Lookup Agent. Use the `list_all_features` and `get_feature_metadata` tools to answer queries.";
        }

        return new ChatCompletionAgent
        {
            Name = "FeatureLookupAgent",
            Description = "Identifies features from natural language queries and extracts metadata",
            Instructions = systemPrompt,
            Kernel = agentKernel,
            Arguments = new KernelArguments(
                new GeminiPromptExecutionSettings
                {
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                })
        };
    }
}
