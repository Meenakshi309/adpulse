using Xunit;

public class CampaignRulesTests
{
    [Theory] // Given a campaign, when validated, then it is accepted or rejected
    [InlineData("Diwali Sale", 5000, true)]
    [InlineData("", 5000, false)]
    [InlineData("Diwali Sale", 0, false)]
    public void Given_a_campaign_When_validated_Then_result_matches(string name, int budget, bool valid)
        => Assert.Equal(valid, CampaignRules.Validate(new NewCampaign(name, budget)) is null);
}
