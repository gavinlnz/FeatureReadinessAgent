namespace FeatureReadinessAgent.Models;

/// <summary>
/// Complete feature metadata extracted from JIRA issue data.
/// </summary>
public record FeatureMetadata
{
    public required string FeatureId { get; init; }
    public required string JiraKey { get; init; }
    public required string Summary { get; init; }
    public required string CurrentStage { get; init; }
    public required string Priority { get; init; }
    public required string Assignee { get; init; }
    public required string Project { get; init; }
    public string? CustomFeatureId { get; init; }         // customfield_10001 (e.g., "FEAT-MS-001")
    public string? Description { get; init; }
}
