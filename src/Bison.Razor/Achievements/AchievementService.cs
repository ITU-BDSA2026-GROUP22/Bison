using Bison.Razor.Data;
using Bison.Razor.Models;

namespace Bison.Razor.Achievements;

public class AchievementService
{
    private readonly BisonDBContext _db;
    private readonly List<IAchievement> _achievements;

    public AchievementService(BisonDBContext db, IEnumerable<IAchievement> achievements)
    {
        _db = db;
        _achievements = new List<IAchievement>(achievements);
    }

    public List<AchievementStatus> GetAchievementsForAuthor(string authorName)
    {
        List<AchievementStatus> statuses = new List<AchievementStatus>();

        Author? author = _db.Authors.FirstOrDefault(a => a.Name == authorName);

        if (author == null)
        {
            return statuses;
        }

        AchievementContext context = new AchievementContext(author.AuthorId, author.Name, _db);

        foreach (IAchievement achievement in _achievements)
        {
            AchievementProgress progress = achievement.GetProgress(context);
            AchievementStatus status = new AchievementStatus(achievement, progress);
            statuses.Add(status);
        }

        return statuses;
    }
}
