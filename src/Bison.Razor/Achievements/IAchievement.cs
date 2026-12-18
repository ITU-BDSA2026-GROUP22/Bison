namespace Bison.Razor.Achievements;

public interface IAchievement
{
    string Group { get; }
    string Title { get; }
    string Description { get; }
    string IconPath { get; }

    Task<AchievementProgress> GetProgressAsync(AchievementContext context);
}
