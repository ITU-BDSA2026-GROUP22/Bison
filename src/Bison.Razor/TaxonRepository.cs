using Bison.Infrastructure.Data;
using Bison.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor;

public interface ITaxonRepository
{
    Task<Taxon?> GetTaxonAsync(int taxonId);

    Task<List<Taxon>> GetTaxonsWithNamesAsync();
}

public class TaxonRepository : ITaxonRepository
{
    private readonly BisonDBContext _db;

    public TaxonRepository(BisonDBContext db)
    {
        _db = db;
    }

    public async Task<Taxon?> GetTaxonAsync(int taxonId)
    {
        return await _db.Taxons.FirstOrDefaultAsync(t => t.TaxonId == taxonId);
    }

    // The taxons shown in dropdowns: only the ones with a Danish name, sorted by name
    public async Task<List<Taxon>> GetTaxonsWithNamesAsync()
    {
        return await _db.Taxons
            .Where(t => !string.IsNullOrWhiteSpace(t.VernacularName))
            .OrderBy(t => t.VernacularName)
            .ToListAsync();
    }
}