using FeatureReadinessAgent.Models;

namespace FeatureReadinessAgent.State;

/// <summary>
/// Shared state that flows through the entire assessment workflow.
/// </summary>
public class FeatureReadinessState
{
    // Feature metadata (populated by Feature Lookup Agent)
    public string? FeatureId { get; set; }
    public string? FeatureKey { get; set; }
    public string? CurrentStage { get; set; }
    public string? TargetEnvironment { get; set; }  // "UAT" or "Production"
    public string? Error { get; set; }

    // Assessment results (populated by Coordinator in later steps)
    public DeploymentDecision? Decision { get; set; }
    public CriteriaAssessment? CriteriaAssessment { get; set; }

    // Log of human-readable messages tracking workflow progress
    public List<string> ConversationLog { get; set; } = new();
}
