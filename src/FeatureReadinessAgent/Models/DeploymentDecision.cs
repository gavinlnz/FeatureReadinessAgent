namespace FeatureReadinessAgent.Models;

/// <summary>
/// Final deployment decision.
/// </summary>
public enum DeploymentDecision
{
    Go,
    NoGo,
    GoWithRisks
}

public static class DeploymentDecisionExtensions
{
    public static string ToDisplayName(this DeploymentDecision decision)
    {
        return decision switch
        {
            DeploymentDecision.Go => "GO",
            DeploymentDecision.NoGo => "NO_GO",
            DeploymentDecision.GoWithRisks => "GO_WITH_RISKS",
            _ => decision.ToString()
        };
    }
}
