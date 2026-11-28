using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Razor.Models;


namespace Bison.Razor.Pages;

public class UserTimelineModel : PageModel
{
    private readonly IObservationRepository _observationRepository;    private readonly int _pageSize = 32;
    public List<ObservationViewModel> Observations { get; set; } = new List<ObservationViewModel>();
    public int CurrentPage { get; set; } = 1;
    public bool HasNextPage { get; set; } = false;

    public UserTimelineModel(IObservationRepository observationRepository)
    {
        _observationRepository = observationRepository;
    }

    
    public async Task<ActionResult> OnGetAsync(string author, [FromQuery] int page = 1)
    {
        if (page < 1)
        {
            page = 1;
        }

        CurrentPage = page;
        List<Observation> observations = await _observationRepository.GetObservationsFromAuthorAsync(author, page);
        int totalObservations = await _observationRepository.CountObservationsFromAuthorAsync(author);

        Observations = observations
            .Select(o => new ObservationViewModel(
                o.PostId,
                o.Author.Name,
                o.Text,
                o.TimeStamp.ToString("MM/dd/yy H:mm:ss"),
                o.PictureId))
            .ToList();

        HasNextPage = page * _observationRepository.PageSize < totalObservations;

        return Page();
    }

}
