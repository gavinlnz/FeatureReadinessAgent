using FeatureReadinessAgent.Models;
using FeatureReadinessAgent.State;
using Xunit;

namespace FeatureReadinessAgent.Tests.State;

public class FeatureReadinessStateTests
{
    [Fact]
    [Trait("Category", "Unit")]
    public void DefaultInitialization_ShouldHaveEmptyFields()
    {
        var state = new FeatureReadinessState();

        Assert.Null(state.FeatureId);
        Assert.Null(state.FeatureKey);
        Assert.Null(state.CurrentStage);
        Assert.Null(state.TargetEnvironment);
        Assert.Null(state.Error);
        Assert.Null(state.Decision);
        Assert.Null(state.CriteriaAssessment);
        Assert.Empty(state.ConversationLog);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void IncrementalUpdates_ShouldKeepOtherFieldsIntact()
    {
        var state = new FeatureReadinessState { FeatureKey = "PLAT-123" };
        
        state.TargetEnvironment = "UAT";

        Assert.Equal("PLAT-123", state.FeatureKey);
        Assert.Equal("UAT", state.TargetEnvironment);
        Assert.Null(state.Decision);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void ConversationLog_ShouldAccumulateEntries()
    {
        var state = new FeatureReadinessState();
        
        state.ConversationLog.Add("First message");
        state.ConversationLog.Add("Second message");

        Assert.Equal(2, state.ConversationLog.Count);
        Assert.Equal("Second message", state.ConversationLog[1]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void DeploymentDecision_ToDisplayName_Works()
    {
        Assert.Equal("GO", DeploymentDecision.Go.ToDisplayName());
        Assert.Equal("NO_GO", DeploymentDecision.NoGo.ToDisplayName());
        Assert.Equal("GO_WITH_RISKS", DeploymentDecision.GoWithRisks.ToDisplayName());
    }
}
