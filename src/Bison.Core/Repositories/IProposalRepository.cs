using Bison.Core.Models;

namespace Bison.Core.Repositories;

public interface IProposalRepository
{
    Task AddProposalAsync(Proposal proposal);

    Task<List<Proposal>> GetProposalsByAuthorIdAsync(int authorId);

    Task<int> CountProposalsFromAuthorAsync(string authorName);
}
