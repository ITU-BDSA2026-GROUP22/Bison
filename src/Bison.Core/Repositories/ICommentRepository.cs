using Bison.Core.Models;

namespace Bison.Core.Repositories;

public interface ICommentRepository
{
    Task AddCommentAsync(Comment comment);

    Task<List<Comment>> GetCommentsByAuthorIdAsync(int authorId);

    Task<int> CountCommentsFromAuthorAsync(string authorName);
}
