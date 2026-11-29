using Bison.Razor.Data;
using Bison.Razor.Models;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor;

public interface IAuthorRepository
{
    Task<Author?> GetAuthorByEmailAsync(string email);

    Task<Author?> GetAuthorByNameAsync(string name);

    Task AddAuthorAsync(Author author);
}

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
}