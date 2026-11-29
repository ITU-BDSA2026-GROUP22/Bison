namespace Bison.Razor.Achievements;

public static class AchievementList
{
    public static void Register(IServiceCollection services)
    {
        services.AddSingleton<IAchievement>(new ScoutAchievement("Novice", 1));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Apprentice", 10));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Journeyman", 100));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Expert", 1000));
        services.AddSingleton<IAchievement>(new ScoutAchievement("Master", 10000));

        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Novice", 1));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Apprentice", 10));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Journeyman", 100));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Expert", 1000));
        services.AddSingleton<IAchievement>(new OrnithologistAchievement("Master", 10000));
    }
}
