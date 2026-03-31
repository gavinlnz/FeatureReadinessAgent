using System.Text.Json;
using FeatureReadinessAgent.Models;
using Xunit;

namespace FeatureReadinessAgent.Tests.Models;

public class CriteriaAssessmentTests
{
    [Fact]
    [Trait("Category", "Unit")]
    public void Creation_WithFullData_ShouldSucceed()
    {
        var assessment = new CriteriaAssessment
        {
            CriteriaMet = 3,
            CriteriaTotal = 5,
            Blockers = { "No test coverage" },
            Risks = { "Slow performance" },
            CriteriaDetails = 
            {
                ["Test Coverage"] = new CriterionAssessment
                {
                    Status = "fail",
                    Value = "40%",
                    Threshold = "60%",
                    Evidence = "Sonar report",
                    Message = "Coverage too low"
                }
            }
        };

        Assert.Equal(3, assessment.CriteriaMet);
        Assert.Equal(5, assessment.CriteriaTotal);
        Assert.Single(assessment.Blockers);
        Assert.Single(assessment.Risks);
        Assert.Single(assessment.CriteriaDetails);
        Assert.Equal("fail", assessment.CriteriaDetails["Test Coverage"].Status);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Serialization_RoundTrip_Works()
    {
        var init = new CriteriaAssessment
        {
            CriteriaMet = 2,
            CriteriaTotal = 2,
            CriteriaDetails = 
            {
                ["Test"] = new CriterionAssessment { Status = "pass" }
            }
        };

        var json = JsonSerializer.Serialize(init);
        var restored = JsonSerializer.Deserialize<CriteriaAssessment>(json);

        Assert.NotNull(restored);
        Assert.Equal(2, restored.CriteriaMet);
        Assert.Single(restored.CriteriaDetails);
        Assert.Equal("pass", restored.CriteriaDetails["Test"].Status);
    }
}
