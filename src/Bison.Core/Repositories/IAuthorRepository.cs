using Bison.Core.Models;

namespace Bison.Core.Repositories;

public interface IAuthorRepository
{
    Task<Author?> GetAuthorByEmailAsync(string email);

    Task<Author?> GetAuthorByNameAsync(string name);

    Task AddAuthorAsync(Author author);

    Task ForgetAuthorAsync(int authorId, bool keepObservations);
}