using dotenv.net;
using Microsoft.Extensions.Configuration;

namespace FeatureReadinessAgent.Configuration;

/// <summary>
/// Helper class to load configuration from .env files and environment variables.
/// </summary>
public static class ConfigurationLoader
{
    /// <summary>
    /// Loads the .env file if it exists.
    /// Traverses upwards to find the .env file from the current execution directory.
    /// </summary>
    public static void LoadEnv()
    {
        var options = new DotEnvOptions(
            probeForEnv: true,
            probeLevelsToSearch: 5
        );
        DotEnv.Load(options);
    }

    /// <summary>
    /// Builds and binds the configuration to the AppSettings record.
    /// </summary>
    public static AppSettings Load()
    {
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var settings = new AppSettings
        {
            GoogleApiKey = configuration["GOOGLE_API_KEY"] ?? throw new InvalidOperationException("GOOGLE_API_KEY is required"),
            ModelName = configuration["MODEL_NAME"] ?? "gemini-2.0-flash",
            Temperature = double.TryParse(configuration["TEMPERATURE"], out double temp) ? temp : 0.0,
            MaxTokens = int.TryParse(configuration["MAX_TOKENS"], out int tokens) ? tokens : null,
            DataDirectory = configuration["DATA_DIRECTORY"] ?? "../data/incoming/",
            LangfusePublicKey = configuration["LANGFUSE_PUBLIC_KEY"],
            LangfuseSecretKey = configuration["LANGFUSE_SECRET_KEY"],
            LangfuseBaseUrl = configuration["LANGFUSE_BASE_URL"]
        };

        return settings;
    }
}
