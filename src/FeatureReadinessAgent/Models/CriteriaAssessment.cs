namespace FeatureReadinessAgent.Models;

/// <summary>
/// Overall assessment results returned by the Coordinator Agent.
/// </summary>
public record CriteriaAssessment
{
    public int CriteriaMet { get; init; }
    public int CriteriaTotal { get; init; }
    public List<string> Blockers { get; init; } = new();
    public List<string> Risks { get; init; } = new();
    public Dictionary<string, CriterionAssessment> CriteriaDetails { get; init; } = new();
}
