namespace FeatureReadinessAgent.Configuration;

/// <summary>
/// Strongly-typed configuration record for the Feature Readiness Agent.
/// </summary>
public record AppSettings
{
    public required string GoogleApiKey { get; init; }
    public required string ModelName { get; init; }
    public required double Temperature { get; init; }
    public int? MaxTokens { get; init; }
    public required string DataDirectory { get; init; }
    public string? LangfusePublicKey { get; init; }
    public string? LangfuseSecretKey { get; init; }
    public string? LangfuseBaseUrl { get; init; }
}
