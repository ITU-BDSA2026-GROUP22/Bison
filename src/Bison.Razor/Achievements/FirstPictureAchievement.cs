namespace Bison.Razor.Achievements;

public class FirstPictureAchievement : IAchievement
{
    private readonly string _iconPath;

    public FirstPictureAchievement(string iconPath)
    {
        _iconPath = iconPath;
    }

    public string Group
    {
        get
        {
            return "Photographer";
        }
    }

    public string Title
    {
        get
        {
            return "Photographer";
        }
    }

    public string Description
    {
        get
        {
            return "Post an observation with a picture";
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
        int pictureCount = await context.Observations.CountObservationsWithPictureFromAuthorAsync(context.AuthorName);
        return new AchievementProgress(pictureCount, 1);
    }
}
