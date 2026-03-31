namespace FeatureReadinessAgent.Models;

/// <summary>
/// Result for an individual criterion assessment.
/// </summary>
public record CriterionAssessment
{
    public string Status { get; init; } = "fail"; // "pass" or "fail"
    public string Value { get; init; } = string.Empty;
    public string Threshold { get; init; } = string.Empty;
    public string Evidence { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}
