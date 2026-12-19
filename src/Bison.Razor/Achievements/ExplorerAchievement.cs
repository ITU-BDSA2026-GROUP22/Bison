namespace Bison.Razor.Achievements;

public class ExplorerAchievement : IAchievement
{
    private readonly int _requiredSpecies;
    private readonly string _iconPath;

    public ExplorerAchievement(int requiredSpecies, string iconPath)
    {
        _requiredSpecies = requiredSpecies;
        _iconPath = iconPath;
    }

    public string Group
    {
        get
        {
            return "Explorer";
        }
    }

    public string Title
    {
        get
        {
            return "Explorer";
        }
    }

    public string Description
    {
        get
        {
            return "Observe " + _requiredSpecies + " different species";
        }
    }

    public string IconPath
    {
        get
        {
            return _iconPath;
        }
    }

    public async Task<AchievementProgress> GetProgressAsync(AchievementContext context)
    {
        int speciesCount = await context.Observations.CountDifferentTaxaFromAuthorAsync(context.AuthorName);
        return new AchievementProgress(speciesCount, _requiredSpecies);
    }
}
