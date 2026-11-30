namespace Bison.Razor.Achievements;

public class ScoutAchievement : IAchievement
{
    private readonly string _tierName;
    private readonly int _requiredObservations;

    public ScoutAchievement(string tierName, int requiredObservations)
    {
        _tierName = tierName;
        _requiredObservations = requiredObservations;
    }

    public string Title
    {
        get
        {
            return _tierName + " scout";
        }
    }

    public string Description
    {
        get
        {
            if (_requiredObservations == 1)
            {
                return "Post 1 observation";
            }
            else
            {
                return "Post " + _requiredObservations + " observations";
            }
        }
    }

    public async Task<AchievementProgress> GetProgressAsync(AchievementContext context)
    {
        int observationCount = await context.Observations.CountObservationsFromAuthorAsync(context.AuthorName);
        return new AchievementProgress(observationCount, _requiredObservations);
    }
}
