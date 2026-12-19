namespace Bison.Razor.Achievements;

public class FirstCommentAchievement : IAchievement
{
    private readonly string _iconPath;

    public FirstCommentAchievement(string iconPath)
    {
        _iconPath = iconPath;
    }

    public string Group
    {
        get
        {
            return "Chatterbox";
        }
    }

    public string Title
    {
        get
        {
            return "Chatterbox";
        }
    }

    public string Description
    {
        get
        {
            return "Post your first comment";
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
        int commentCount = await context.Observations.CountCommentsFromAuthorAsync(context.AuthorName);
        return new AchievementProgress(commentCount, 1);
    }
}
