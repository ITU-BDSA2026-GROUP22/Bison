namespace Bison.Razor.Achievements;

public static class AchievementList
{
    public const string PlaceholderIcon = "/images/achievements/placeholder.svg";

    public static void Register(IServiceCollection services)
    {
        services.AddSingleton<IAchievement>(new ScoutAchievement("Novice", 1, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Apprentice", 10, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Journeyman", 100, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Expert", 1000, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Master", 10000, PlaceholderIcon));

        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Novice", 1, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Apprentice", 10, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Journeyman", 100, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Expert", 1000, PlaceholderIcon));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Master", 10000, PlaceholderIcon));

        services.AddSingleton<IAchievement>(new FirstCommentAchievement(PlaceholderIcon));
        services.AddSingleton<IAchievement>(new FirstPictureAchievement(PlaceholderIcon));
        services.AddSingleton<IAchievement>(new ExplorerAchievement(5, PlaceholderIcon));
    }
}
