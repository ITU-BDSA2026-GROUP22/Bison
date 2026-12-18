using Bison.Core.Models;

namespace Bison.Core.Repositories;

public interface ITaxonRepository
{
    Task<Taxon?> GetTaxonAsync(int taxonId);

    Task<List<Taxon>> GetTaxonsWithNamesAsync();
}