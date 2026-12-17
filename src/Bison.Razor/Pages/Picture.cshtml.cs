using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.Models;
using Bison.Core.Repositories;

namespace Bison.Razor.Pages;

public class PictureModel : PageModel {
    private readonly IObservationRepository _observationRepository;

    public PictureModel(IObservationRepository observationRepository) {
        _observationRepository = observationRepository;
    }

    public async Task<IActionResult> OnGetAsync(int id) {
        Picture? picture = await _observationRepository.GetPictureAsync(id);

        if (picture == null) {
            return NotFound();
        }

        return File(picture.Data, picture.ContentType);
    }
}
