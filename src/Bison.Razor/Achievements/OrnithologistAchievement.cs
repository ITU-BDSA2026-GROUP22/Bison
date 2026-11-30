namespace Bison.Razor.Achievements;

public class OrnithologistAchievement : IAchievement
{
    private readonly string _tierName;
    private readonly int _requiredProposals;

    public OrnithologistAchievement(string tierName, int requiredProposals)
    {
        _tierName = tierName;
        _requiredProposals = requiredProposals;
    }

    public string Title
    {
        get
        {
            return _tierName + " ornithologist";
        }
    }

    public string Description
    {
        get
        {
            if (_requiredProposals == 1)
            {
                return "Post 1 proposal";
            }
            else
            {
                return "Post " + _requiredProposals + " proposals";
            }
        }
    }

    public async Task<AchievementProgress> GetProgressAsync(AchievementContext context)
    {
        int proposalCount = await context.Observations.CountProposalsFromAuthorAsync(context.AuthorName);
        return new AchievementProgress(proposalCount, _requiredProposals);
    }
}
