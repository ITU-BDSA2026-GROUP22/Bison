using Bison.Core.Repositories;

namespace Bison.Razor.Achievements;

public class AchievementContext
{
    public int AuthorId { get; }
    public string AuthorName { get; }
    public IObservationRepository Observations { get; }
    public IProposalRepository Proposals { get; }

    public AchievementContext(int authorId, string authorName, IObservationRepository observations, IProposalRepository proposals)
    {
        AuthorId = authorId;
        AuthorName = authorName;
        Observations = observations;
        Proposals = proposals;
    }
}
