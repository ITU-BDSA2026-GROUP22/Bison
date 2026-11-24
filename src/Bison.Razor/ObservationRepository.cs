using Bison.Razor.Data;
using Bison.Razor.Models;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor;


public interface IObservationRepository
{
    int PageSize { get; }

    Task<List<Observation>> GetAllObservationsAsync();

    Task<List<Observation>> GetObservationsFromAuthorAsync(string authorName, int page);

    Task<int> CountObservationsFromAuthorAsync(string authorName);

    Task<Taxon?> GetTaxonAsync(int taxonId);

    Task<List<Taxon>> GetTaxonsWithNamesAsync();

    Task<Author?> GetAuthorByEmailAsync(string email);

    Task AddObservationAsync(Observation observation);
}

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

    public async Task<Taxon?> GetTaxonAsync(int taxonId)
    {
        return await _db.Taxons.FirstOrDefaultAsync(t => t.TaxonId == taxonId);
    }

    // taxons in drop down sorted by name
    public async Task<List<Taxon>> GetTaxonsWithNamesAsync()
    {
        return await _db.Taxons
            .Where(t => !string.IsNullOrWhiteSpace(t.VernacularName))
            .OrderBy(t => t.VernacularName)
            .ToListAsync();
    }

    public async Task<Author?> GetAuthorByEmailAsync(string email)
    {
        return await _db.Authors.FirstOrDefaultAsync(a => a.Email == email);
    }

    public async Task AddObservationAsync(Observation observation)
    {
        _db.Observations.Add(observation);
        await _db.SaveChangesAsync();
    }
}