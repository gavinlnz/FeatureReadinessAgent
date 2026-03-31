using System.Diagnostics;
using System.Text;
using FeatureReadinessAgent.Configuration;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace FeatureReadinessAgent.Observability;

/// <summary>
/// Handles the setup and configuration of OpenTelemetry for the agent.
/// </summary>
public static class TelemetrySetup
{
    /// <summary>
    /// The activity source for manual tracing across the Agent.
    /// </summary>
    public static readonly ActivitySource Source = new("FeatureReadinessAgent.Core");

    /// <summary>
    /// Configures OpenTelemetry tracing to export Semantic Kernel spans to Langfuse.
    /// </summary>
    public static TracerProvider? ConfigureTracing(AppSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.LangfuseBaseUrl) || 
            string.IsNullOrWhiteSpace(settings.LangfusePublicKey) || 
            string.IsNullOrWhiteSpace(settings.LangfuseSecretKey))
        {
            Console.WriteLine("Warning: Langfuse observability configuration is incomplete. Tracing is disabled.");
            return null;
        }

        // Disable Semantic Kernel diagnostic output for LLM spans to prevent flooding
        AppContext.SetSwitch(
            "Microsoft.SemanticKernel.Experimental.GenAI.EnableOTelDiagnosticsSensitive",
            false);

        var resourceBuilder = ResourceBuilder
            .CreateDefault()
            .AddService("FeatureReadinessAgent");

        return Sdk.CreateTracerProviderBuilder()
            .SetResourceBuilder(resourceBuilder)
            .AddSource("Microsoft.SemanticKernel*")
            .AddSource("FeatureReadinessAgent.*")
            .AddConsoleExporter()
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri($"{settings.LangfuseBaseUrl.TrimEnd('/')}/api/public/otel/v1/traces");
                options.Headers = $"Authorization=Basic {Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(
                        $"{settings.LangfusePublicKey}:{settings.LangfuseSecretKey}"))}";
                options.Protocol = OtlpExportProtocol.HttpProtobuf;
            })
            .Build();
    }
}
