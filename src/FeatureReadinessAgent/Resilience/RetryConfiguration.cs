namespace FeatureReadinessAgent.Resilience;

public record RetryConfiguration
{
    public int MaxRetryAttempts { get; init; } = 3;
    public double BackoffBaseSeconds { get; init; } = 2.0;
}
