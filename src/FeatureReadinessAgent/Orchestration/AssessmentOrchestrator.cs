using System.Diagnostics;
using System.Text;
using FeatureReadinessAgent.Agents;
using FeatureReadinessAgent.Configuration;
using FeatureReadinessAgent.State;
using FeatureReadinessAgent.Observability;
using FeatureReadinessAgent.Resilience;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Polly.Retry;

namespace FeatureReadinessAgent.Orchestration;

public class AssessmentOrchestrator
{
    private readonly ChatCompletionAgent _lookupAgent;
    private readonly ChatCompletionAgent _coordinatorAgent;
    private readonly AsyncRetryPolicy _retryPolicy;

    public AssessmentOrchestrator(Kernel kernel, AppSettings settings)
    {
        _lookupAgent = FeatureLookupAgentFactory.Create(kernel, settings.DataDirectory);
        _coordinatorAgent = CoordinatorAgentFactory.Create(kernel);
        _retryPolicy = RetryPolicies.CreateLlmRetryPolicy(new RetryConfiguration());
    }

    public async Task<FeatureReadinessState> RunAssessmentAsync(string userQuery)
    {
        var state = new FeatureReadinessState();
        state.ConversationLog.Add($"User: {userQuery}");

        using var pipelineSpan = TelemetrySetup.Source.StartActivity("assessment_pipeline");
        pipelineSpan?.SetTag("user_query", userQuery);

        // 1. Feature Lookup Phase
        await RunLookupPhaseAsync(state, userQuery);

        if (!string.IsNullOrEmpty(state.Error))
        {
            state.ConversationLog.Add($"Error: {state.Error}");
            pipelineSpan?.SetTag("error", state.Error);
            return state; // Stop pipeline if feature not found
        }

        // 2. Coordinator Phase
        await RunCoordinatorPhaseAsync(state);

        return state;
    }

    private async Task RunLookupPhaseAsync(FeatureReadinessState state, string query)
    {
        using var span = TelemetrySetup.Source.StartActivity("lookup_feature");
        
        var chatHistory = new ChatHistory();
        chatHistory.AddUserMessage(query);

        var responseBuilder = new StringBuilder();

        await _retryPolicy.ExecuteAsync(async () =>
        {
            await foreach (var message in _lookupAgent.InvokeAsync(chatHistory))
            {
                if (message is AgentResponseItem<ChatMessageContent> agentResponse)
                {
                    responseBuilder.AppendLine(agentResponse.Message.Content);
                }
            }
        });

        var response = responseBuilder.ToString().Trim();
        state.ConversationLog.Add($"Lookup Agent: {response}");

        // Simplistic extraction based on output format
        if (response.Contains("Error", StringComparison.OrdinalIgnoreCase) || response.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            state.Error = "Feature could not be identified.";
        }
        else
        {
            state.FeatureId = ExtractValue(response, "Feature ID");
            state.FeatureKey = ExtractValue(response, "JIRA Key");
            state.CurrentStage = ExtractValue(response, "Current Stage");
            state.TargetEnvironment = ExtractValue(response, "Target Environment") ?? "Production";
        }
    }

    private async Task RunCoordinatorPhaseAsync(FeatureReadinessState state)
    {
        using var span = TelemetrySetup.Source.StartActivity("coordinator");
        
        var contextMessage = $"Feature {state.FeatureKey} ({state.FeatureId}) found. " +
                             $"Current stage: {state.CurrentStage}. " +
                             $"Target environment: {state.TargetEnvironment}. " +
                             $"Assess readiness.";

        var chatHistory = new ChatHistory();
        chatHistory.AddUserMessage(contextMessage);

        var responseBuilder = new StringBuilder();

        await _retryPolicy.ExecuteAsync(async () =>
        {
            await foreach (var message in _coordinatorAgent.InvokeAsync(chatHistory))
            {
                if (message is AgentResponseItem<ChatMessageContent> agentResponse)
                {
                    responseBuilder.AppendLine(agentResponse.Message.Content);
                }
            }
        });

        var response = responseBuilder.ToString().Trim();
        state.ConversationLog.Add($"Coordinator Agent: {response}");
    }

    private string? ExtractValue(string text, string key)
    {
        var lines = text.Split('\n');
        foreach (var line in lines)
        {
            if (line.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                var parts = line.Split(':', 2);
                if (parts.Length == 2)
                {
                    var val = parts[1].Trim();
                    return val.Replace("**", ""); 
                }
            }
        }
        return null;
    }
}
