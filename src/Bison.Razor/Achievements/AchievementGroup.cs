namespace Bison.Razor.Achievements;

public class AchievementGroup
{
    public string Name { get; }
    public List<AchievementStatus> Tiers { get; }

    public AchievementGroup(string name)
    {
        Name = name;
        Tiers = new List<AchievementStatus>();
    }

    public List<AchievementStatus> VisibleTiers
    {
        get
        {
            List<AchievementStatus> visibleTiers = new List<AchievementStatus>();

            foreach (AchievementStatus tier in Tiers)
            {
                visibleTiers.Add(tier);

                if (tier.Progress.IsUnlocked == false)
                {
                    break;
                }
            }

            return visibleTiers;
        }
    }

    public int HiddenTierCount
    {
        get
        {
            int hiddenTierCount = Tiers.Count - VisibleTiers.Count;
            return hiddenTierCount;
        }
    }
}
