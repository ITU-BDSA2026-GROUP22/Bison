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
}
