using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Bison.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public class ObservationRepository : IObservationRepository
{
    private readonly BisonDBContext _db;

    public int PageSize { get; } = 32;

    public ObservationRepository(BisonDBContext db)
    {
        _db = db;
    }

    // All observations with their author and taxon (the taxon is needed for filtering)
    public async Task<List<Observation>> GetAllObservationsAsync()
    {
        return await _db.Observations
            .Include(o => o.Author)
            .Include(o => o.Taxon)
            .ThenInclude(t => t.Parent)
            .ToListAsync();
    }

    // One page of an author's observations newest first. Pages start at 1.
    public async Task<List<Observation>> GetObservationsFromAuthorAsync(string authorName, int page)
    {
        return await _db.Observations
            .Include(o => o.Author)
            .Where(o => o.Author.Name == authorName)
            .OrderByDescending(o => o.TimeStamp)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }

    public async Task<int> CountObservationsFromAuthorAsync(string authorName)
    {
        return await _db.Observations.CountAsync(o => o.Author.Name == authorName);
    }

    public async Task<int> CountProposalsFromAuthorAsync(string authorName)
    {
        return await _db.Proposals.CountAsync(p => p.Author.Name == authorName);
    }

    public async Task<int> CountCommentsFromAuthorAsync(string authorName)
    {
        return await _db.Comments.CountAsync(c => c.Author.Name == authorName);
    }

    public async Task<int> CountObservationsWithPictureFromAuthorAsync(string authorName)
    {
        return await _db.Observations.CountAsync(o => o.Author.Name == authorName && o.PictureId != null);
    }

    public async Task<int> CountDifferentTaxaFromAuthorAsync(string authorName)
    {
        return await _db.Observations
            .Where(o => o.Author.Name == authorName)
            .Select(o => o.TaxonId)
            .Distinct()
            .CountAsync();
    }

    public async Task<Observation?> GetObservationAsync(int id)
    {
        return await _db.Observations
            .Include(o => o.Author)
            .Include(o => o.Comments)
                .ThenInclude(c => c.Author)
            .Include(o => o.Proposals)
                .ThenInclude(p => p.Author)
            .FirstOrDefaultAsync(o => o.PostId == id);
    }

    public async Task AddObservationAsync(Observation observation)
    {
        _db.Observations.Add(observation);
        await _db.SaveChangesAsync();
    }

    public async Task AddCommentAsync(Comment comment)
    {
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
    }

    public async Task AddProposalAsync(Proposal proposal)
    {
        _db.Proposals.Add(proposal);
        await _db.SaveChangesAsync();
    }

    public async Task<Picture?> GetPictureAsync(int id)
    {
        return await _db.Pictures.FindAsync(id);
    }

    public async Task<List<Observation>> GetObservationsByAuthorIdAsync(int authorId)
    {
        return await _db.Observations
            .Include(o => o.Taxon)
            .Where(o => o.AuthorId == authorId)
            .OrderByDescending(o => o.TimeStamp)
            .ToListAsync();
    }

    public async Task<List<Comment>> GetCommentsByAuthorIdAsync(int authorId)
    {
        return await _db.Comments
            .Where(c => c.AuthorId == authorId)
            .OrderByDescending(c => c.TimeStamp)
            .ToListAsync();
    }

    public async Task<List<Proposal>> GetProposalsByAuthorIdAsync(int authorId)
    {
        return await _db.Proposals
            .Include(p => p.Taxon)
            .Where(p => p.AuthorId == authorId)
            .OrderByDescending(p => p.TimeStamp)
            .ToListAsync();
    }
}