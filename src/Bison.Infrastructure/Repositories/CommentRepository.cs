using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Bison.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly BisonDBContext _db;

    public CommentRepository(BisonDBContext db)
    {
        _db = db;
    }

    public async Task AddCommentAsync(Comment comment)
    {
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Comment>> GetCommentsByAuthorIdAsync(int authorId)
    {
        return await _db.Comments
            .Where(c => c.AuthorId == authorId)
            .OrderByDescending(c => c.TimeStamp)
            .ToListAsync();
    }

    public async Task<int> CountCommentsFromAuthorAsync(string authorName)
    {
        return await _db.Comments.CountAsync(c => c.Author.Name == authorName);
    }
}
