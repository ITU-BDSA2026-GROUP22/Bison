using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Bison.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly BisonDBContext _db;

    public AuthorRepository(BisonDBContext db)
    {
        _db = db;
    }

    public async Task<Author?> GetAuthorByEmailAsync(string email)
    {
        return await _db.Authors.FirstOrDefaultAsync(a => a.Email == email);
    }

    public async Task<Author?> GetAuthorByNameAsync(string name)
    {
        return await _db.Authors.FirstOrDefaultAsync(a => a.Name == name);
    }

    public async Task AddAuthorAsync(Author author)
    {
        _db.Authors.Add(author);
        await _db.SaveChangesAsync();
    }

    // Forget an author and all their comments and proposals. If keepObservations is true, the author's observations are kept but the author is anonymized.
    
    public async Task ForgetAuthorAsync(int authorId, bool keepObservations)
    {
        Author? author = await _db.Authors.FindAsync(authorId);

        if (author == null)
        {
            return;
        }

        List<Comment> comments = await _db.Comments.Where(c => c.AuthorId == authorId).ToListAsync();
        List<Proposal> proposals = await _db.Proposals.Where(p => p.AuthorId == authorId).ToListAsync();

        _db.Comments.RemoveRange(comments);
        _db.Proposals.RemoveRange(proposals);

        if (keepObservations)
        {
            author.Name = "Deleted user";
            author.Email = $"deleted-{authorId}@deleted.local";
        }
        else
        {
            List<Observation> observations = await _db.Observations.Where(o => o.AuthorId == authorId).ToListAsync();

            _db.Observations.RemoveRange(observations);
            _db.Authors.Remove(author);
        }

        await _db.SaveChangesAsync();
    }
}
