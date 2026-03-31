namespace FeatureReadinessAgent.Models;

/// <summary>
/// Summary of a feature for listing purposes.
/// </summary>
public record FeatureSummary
{
    public required string FeatureId { get; init; }      // e.g., "feature1"
    public required string JiraKey { get; init; }         // e.g., "PLAT-1523"
    public required string Summary { get; init; }         // e.g., "Maintenance Scheduling & Alert System"
    public required string CurrentStage { get; init; }    // e.g., "UAT"
}
