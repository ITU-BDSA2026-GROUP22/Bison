using Bison.Core.Models;

namespace Bison.Core.Repositories;

public interface IObservationRepository
{
    int PageSize { get; }

    Task<List<Observation>> GetObservationsFromAuthorAsync(string authorName, int page);

    Task<List<Observation>> GetAllObservationsAsync();

    Task<int> CountObservationsFromAuthorAsync(string authorName);

    Task<int> CountObservationsWithPictureFromAuthorAsync(string authorName);

    Task<int> CountDifferentTaxaFromAuthorAsync(string authorName);

    Task<Observation?> GetObservationAsync(int id);

    Task AddObservationAsync(Observation observation);

    Task<Picture?> GetPictureAsync(int id);

    Task<List<Observation>> GetObservationsByAuthorIdAsync(int authorId);
}
