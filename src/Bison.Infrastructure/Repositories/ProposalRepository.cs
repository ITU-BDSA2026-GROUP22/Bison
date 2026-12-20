using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Bison.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public class ProposalRepository : IProposalRepository
{
    private readonly BisonDBContext _db;

    public ProposalRepository(BisonDBContext db)
    {
        _db = db;
    }

    public async Task AddProposalAsync(Proposal proposal)
    {
        _db.Proposals.Add(proposal);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Proposal>> GetProposalsByAuthorIdAsync(int authorId)
    {
        return await _db.Proposals
            .Include(p => p.Taxon)
            .Where(p => p.AuthorId == authorId)
            .OrderByDescending(p => p.TimeStamp)
            .ToListAsync();
    }

    public async Task<int> CountProposalsFromAuthorAsync(string authorName)
    {
        return await _db.Proposals.CountAsync(p => p.Author.Name == authorName);
    }
}
