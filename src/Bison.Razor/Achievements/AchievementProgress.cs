namespace Bison.Razor.Achievements;

public class AchievementProgress
{
    public int Current { get; }
    public int Required { get; }

    public AchievementProgress(int current, int required)
    {
        Current = current;
        Required = required;
    }

    public bool IsUnlocked
    {
        get
        {
            return Current >= Required;
        }
    }
}
