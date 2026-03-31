using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Nodes;
using FeatureReadinessAgent.Models;
using Microsoft.SemanticKernel;

namespace FeatureReadinessAgent.Plugins;

/// <summary>
/// Semantic Kernel plugin providing feature discovery and metadata retrieval tools.
/// </summary>
public class FeatureLookupPlugin
{
    private readonly string _dataDirectory;

    public FeatureLookupPlugin(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
    }

    [KernelFunction("list_all_features")]
    [Description("Lists all available features with basic metadata (feature ID, JIRA key, summary, current stage)")]
    public async Task<string> ListAllFeaturesAsync()
    {
        try
        {
            var summaries = new List<FeatureSummary>();
            
            if (!Directory.Exists(_dataDirectory))
            {
                return JsonSerializer.Serialize(summaries);
            }

            var featureDirs = Directory.GetDirectories(_dataDirectory, "feature*");
            
            foreach (var dir in featureDirs)
            {
                var featureId = Path.GetFileName(dir);
                var jiraFile = Path.Combine(dir, "jira", "feature_issue.json");

                if (File.Exists(jiraFile))
                {
                    var json = await File.ReadAllTextAsync(jiraFile);
                    var node = JsonNode.Parse(json);
                    
                    if (node != null)
                    {
                        var key = node["key"]?.ToString() ?? "Unknown";
                        var summary = node["fields"]?["summary"]?.ToString() ?? "No Summary";
                        var stage = node["fields"]?["status"]?["name"]?.ToString() ?? "Unknown";

                        summaries.Add(new FeatureSummary
                        {
                            FeatureId = featureId,
                            JiraKey = key,
                            Summary = summary,
                            CurrentStage = stage
                        });
                    }
                }
            }

            return JsonSerializer.Serialize(summaries);
        }
        catch (Exception ex)
        {
            return $"Error listing features: {ex.Message}";
        }
    }

    [KernelFunction("get_feature_metadata")]
    [Description("Retrieves full JIRA metadata for a specific feature. Accepts a JIRA key (e.g., 'PLAT-1523'), feature ID (e.g., 'feature1'), or feature name.")]
    public async Task<string> GetFeatureMetadataAsync(
        [Description("The feature identifier — can be a JIRA key, feature ID, or feature name")] 
        string featureIdentifier)
    {
        try
        {
            if (!Directory.Exists(_dataDirectory))
            {
                return "Error: Data directory not found.";
            }

            var featureDirs = Directory.GetDirectories(_dataDirectory, "feature*");
            string? matchedFile = null;
            string? matchedFeatureId = null;

            foreach (var dir in featureDirs)
            {
                var featureId = Path.GetFileName(dir);
                var jiraFile = Path.Combine(dir, "jira", "feature_issue.json");

                if (File.Exists(jiraFile))
                {
                    if (featureId.Equals(featureIdentifier, StringComparison.OrdinalIgnoreCase))
                    {
                        matchedFile = jiraFile;
                        matchedFeatureId = featureId;
                        break;
                    }

                    var json = await File.ReadAllTextAsync(jiraFile);
                    var node = JsonNode.Parse(json);
                    
                    if (node != null)
                    {
                        var key = node["key"]?.ToString() ?? "";
                        var summary = node["fields"]?["summary"]?.ToString() ?? "";

                        if (key.Equals(featureIdentifier, StringComparison.OrdinalIgnoreCase) || 
                            summary.Contains(featureIdentifier, StringComparison.OrdinalIgnoreCase))
                        {
                            matchedFile = jiraFile;
                            matchedFeatureId = featureId;
                            break;
                        }
                    }
                }
            }

            if (matchedFile == null)
            {
                return $"Error: Feature matching '{featureIdentifier}' was not found. Try using list_all_features first.";
            }

            var rawJson = await File.ReadAllTextAsync(matchedFile);
            var issueNode = JsonNode.Parse(rawJson);

            if (issueNode == null)
            {
                return "Error: Could not parse feature JSON.";
            }

            var metadata = new FeatureMetadata
            {
                FeatureId = matchedFeatureId!,
                JiraKey = issueNode["key"]?.ToString() ?? "Unknown",
                Summary = issueNode["fields"]?["summary"]?.ToString() ?? "No Summary",
                CurrentStage = issueNode["fields"]?["status"]?["name"]?.ToString() ?? "Unknown",
                Priority = issueNode["fields"]?["priority"]?["name"]?.ToString() ?? "Unknown",
                Assignee = issueNode["fields"]?["assignee"]?["displayName"]?.ToString() ?? "Unassigned",
                Project = issueNode["fields"]?["project"]?["name"]?.ToString() ?? "Unknown",
                CustomFeatureId = issueNode["fields"]?["customfield_10001"]?.ToString(),
                Description = ExtractDescription(issueNode)
            };

            return JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            return $"Error retrieving specific feature metadata: {ex.Message}";
        }
    }

    private string? ExtractDescription(JsonNode issueNode)
    {
        // Description in JIRA usually can be nested ADF. In these samples, it's ADF.
        // We will just do a fast raw string stringifier or simple extraction for brevity
        // Let's just return the raw node string of the description for the LLM to process.
        var descNode = issueNode["fields"]?["description"];
        return descNode?.ToJsonString();
    }
}
