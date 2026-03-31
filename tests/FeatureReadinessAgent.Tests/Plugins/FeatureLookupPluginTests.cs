using System.Text.Json;
using System.Text.Json.Nodes;
using FeatureReadinessAgent.Plugins;

namespace FeatureReadinessAgent.Tests.Plugins;

public class FeatureLookupPluginTests
{
    private readonly FeatureLookupPlugin _plugin;
    private readonly string _testDataDir;

    public FeatureLookupPluginTests()
    {
        // Adjust path so that tests can load local test data relative to output path
        _testDataDir = Path.Combine(AppContext.BaseDirectory, "TestData", "incoming");
        _plugin = new FeatureLookupPlugin(_testDataDir);
    }

    [Fact]
    public async Task ListAllFeatures_ReturnsAllFeatures()
    {
        // Arrange
        // (Assume TestData/incoming has feature1 and feature2)

        // Act
        var resultJson = await _plugin.ListAllFeaturesAsync();

        // Assert
        Assert.NotNull(resultJson);
        var array = JsonNode.Parse(resultJson) as JsonArray;
        Assert.NotNull(array);
        Assert.True(array.Count >= 2, "Should return at least two features (feature1, feature2).");

        // Verify one of them is feature1
        bool foundFeature1 = false;
        foreach(var item in array)
        {
            var fId = item?["FeatureId"]?.ToString();
            var jKey = item?["JiraKey"]?.ToString();
            
            if(fId == "feature1" && jKey == "PLAT-1523")
            {
                foundFeature1 = true;
                break;
            }
        }
        
        Assert.True(foundFeature1, "Feature1 (PLAT-1523) was not found in listing.");
    }

    [Theory]
    [InlineData("PLAT-1523")]       // By JIRA key
    [InlineData("feature1")]        // By feature ID
    [InlineData("Maintenance")]     // By partial match
    public async Task GetFeatureMetadata_ValidIdentifier_ReturnsMetadata(string identifier)
    {
        // Act
        var resultJson = await _plugin.GetFeatureMetadataAsync(identifier);

        // Assert
        Assert.DoesNotContain("Error", resultJson);
        var node = JsonNode.Parse(resultJson);
        Assert.NotNull(node);

        Assert.Equal("feature1", node["FeatureId"]?.ToString());
        Assert.Equal("PLAT-1523", node["JiraKey"]?.ToString());
        Assert.Equal("Maintenance Scheduling & Alert System", node["Summary"]?.ToString());
        Assert.Equal("UAT", node["CurrentStage"]?.ToString());
    }

    [Fact]
    public async Task GetFeatureMetadata_InvalidIdentifier_ReturnsErrorMessage()
    {
        // Act
        var resultJson = await _plugin.GetFeatureMetadataAsync("NONEXISTENT-999");

        // Assert
        Assert.Contains("Error", resultJson);
    }

    [Fact]
    public async Task ListAllFeatures_EmptyDirectory_ReturnsEmptyList()
    {
        // Arrange
        string emptyDir = Path.Combine(AppContext.BaseDirectory, "TestData", "empty");
        if (!Directory.Exists(emptyDir))
        {
            Directory.CreateDirectory(emptyDir);
        }
        var plugin = new FeatureLookupPlugin(emptyDir);

        // Act
        var resultJson = await plugin.ListAllFeaturesAsync();

        // Assert
        Assert.NotNull(resultJson);
        var array = JsonNode.Parse(resultJson) as JsonArray;
        Assert.NotNull(array);
        Assert.Empty(array);

        // Cleanup
        if (Directory.Exists(emptyDir))
        {
            Directory.Delete(emptyDir);
        }
    }
}
