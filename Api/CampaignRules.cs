public record NewCampaign(string? Name, decimal Budget);
public record Spend(decimal Amount);

public static class CampaignRules
{
    public static string? Validate(NewCampaign c)
    {
        if (string.IsNullOrWhiteSpace(c.Name)) return "Name is required";
        if (c.Name.Length > 100) return "Name must be 100 characters or fewer";
        if (c.Budget <= 0) return "Budget must be greater than zero";
        return null;
    }
}
