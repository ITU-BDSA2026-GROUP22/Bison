using Bison.Core.Models;

using Bison.Core.Repositories;

namespace Bison.Razor.Achievements;

public class AchievementService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly IProposalRepository _proposalRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly List<IAchievement> _achievements;

    public AchievementService(IAuthorRepository authorRepository, IObservationRepository observationRepository, IProposalRepository proposalRepository, ICommentRepository commentRepository, IEnumerable<IAchievement> achievements)
    {
        _authorRepository = authorRepository;
        _observationRepository = observationRepository;
        _proposalRepository = proposalRepository;
        _commentRepository = commentRepository;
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

        AchievementContext context = new AchievementContext(author.AuthorId, author.Name, _observationRepository, _proposalRepository, _commentRepository);

        foreach (IAchievement achievement in _achievements)
        {
            AchievementProgress progress = await achievement.GetProgressAsync(context);
            AchievementStatus status = new AchievementStatus(achievement, progress);
            statuses.Add(status);
        }

        return statuses;
    }

    public async Task<List<AchievementGroup>> GetAchievementGroupsForAuthorAsync(string authorName)
    {
        List<AchievementStatus> statuses = await GetAchievementsForAuthorAsync(authorName);
        List<AchievementGroup> groups = new List<AchievementGroup>();

        foreach (AchievementStatus status in statuses)
        {
            string groupName = status.Achievement.Group;
            AchievementGroup? matchingGroup = null;

            foreach (AchievementGroup group in groups)
            {
                if (group.Name == groupName)
                {
                    matchingGroup = group;
                }
            }

            if (matchingGroup == null)
            {
                matchingGroup = new AchievementGroup(groupName);
                groups.Add(matchingGroup);
            }

            matchingGroup.Tiers.Add(status);
        }

        return groups;
    }
}
