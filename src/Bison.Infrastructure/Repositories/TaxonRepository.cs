using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Bison.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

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
