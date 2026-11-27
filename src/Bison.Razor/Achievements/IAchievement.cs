namespace Bison.Razor.Achievements;

public interface IAchievement
{
    string Title { get; }
    string Description { get; }

    AchievementProgress GetProgress(AchievementContext context);
}
