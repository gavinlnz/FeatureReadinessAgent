using Polly;
using Polly.Retry;

namespace FeatureReadinessAgent.Resilience;

/// <summary>
/// Provides factory methods for creating Polly retry policies.
/// </summary>
public static class RetryPolicies
{
    /// <summary>
    /// Creates a generic retry policy for LLM API calls that handle 429 and transient errors.
    /// </summary>
    public static AsyncRetryPolicy CreateLlmRetryPolicy(RetryConfiguration config)
    {
        return Policy
            .Handle<HttpRequestException>(ex => (int?)ex.StatusCode == 429 || (int?)ex.StatusCode >= 500)
            .Or<TimeoutException>()
            .Or<Exception>(ex => ex.Message.Contains("429") || ex.Message.Contains("Too Many Requests") || ex.Message.Contains("Rate limit"))
            .WaitAndRetryAsync(
                retryCount: config.MaxRetryAttempts,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(config.BackoffBaseSeconds, retryAttempt))
                    + TimeSpan.FromMilliseconds(Random.Shared.Next(0, 1000)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n[Retry {retryCount}/{config.MaxRetryAttempts}]: {exception.Message}. Retrying in {timeSpan.TotalSeconds:F1}s...");
                    Console.ResetColor();
                });
    }
}
