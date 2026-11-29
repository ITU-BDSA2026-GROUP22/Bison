namespace Bison.Razor.Achievements;

public interface IAchievement
{
    string Title { get; }
    string Description { get; }

    Task<AchievementProgress> GetProgressAsync(AchievementContext context);
}
