using Bison.Core.Models;

using Bison.Core.Repositories;

namespace Bison.Razor.Achievements;

public class AchievementService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly List<IAchievement> _achievements;

    public AchievementService(IAuthorRepository authorRepository, IObservationRepository observationRepository, IEnumerable<IAchievement> achievements)
    {
        _authorRepository = authorRepository;
        _observationRepository = observationRepository;
        _achievements = new List<IAchievement>(achievements);
    }

    public async Task<List<AchievementStatus>> GetAchievementsForAuthorAsync(string authorName)
    {
        List<AchievementStatus> statuses = new List<AchievementStatus>();

        Author? author = await _authorRepository.GetAuthorByNameAsync(authorName);

        if (author == null)
        {
            return statuses;
        }

        AchievementContext context = new AchievementContext(author.AuthorId, author.Name, _observationRepository);

        foreach (IAchievement achievement in _achievements)
        {
            AchievementProgress progress = await achievement.GetProgressAsync(context);
            AchievementStatus status = new AchievementStatus(achievement, progress);
            statuses.Add(status);
        }

        return statuses;
    }
}
