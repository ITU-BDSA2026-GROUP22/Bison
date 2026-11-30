namespace Bison.Razor.Achievements;

public class AchievementStatus
{
    public IAchievement Achievement { get; }
    public AchievementProgress Progress { get; }

    public AchievementStatus(IAchievement achievement, AchievementProgress progress)
    {
        Achievement = achievement;
        Progress = progress;
    }
}
