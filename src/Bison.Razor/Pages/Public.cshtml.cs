using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
//using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Bison.Infrastructure.Services;

using Bison.Core.Repositories;

namespace Bison.Razor.Pages;

public class PublicModel : PageModel
{

    [BindProperty]
    [Required]
    [StringLength(500)] // Limit the observation text to 500 characters
    public string ObservationText { get; set; } = "";
    [BindProperty]
    public int TaxonId { get; set; }
    [BindProperty]
    public IFormFile? PictureFile { get; set; }
    [BindProperty]
    public string? PictureLicense { get; set; } = "";
    public List<Taxon> Taxons { get; set; } = new();

    //private readonly IObservationService _service;
    //private readonly BisonDBContext _db;
    //private readonly ITaxonFilterService _taxonFilterService;

    private readonly IObservationRepository _observationRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ITaxonRepository _taxonRepository;
    private readonly ITaxonFilterService _taxonFilterService;

    public List<ObservationViewModel> Observations { get; set; } = new List<ObservationViewModel>();
    public int CurrentPage { get; set; } = 1;
    public bool HasNextPage { get; set; } = false;

    public PublicModel(IObservationRepository observationRepository, IAuthorRepository authorRepository, ITaxonRepository taxonRepository, ITaxonFilterService taxonFilterService)
    {
        _observationRepository = observationRepository;
        _authorRepository = authorRepository;
        _taxonRepository = taxonRepository;
        _taxonFilterService = taxonFilterService;
    }

    public async Task<IActionResult> OnGet([FromQuery] int page = 1, [FromQuery] int? taxon = null)
{
    if (page < 1)
    {
        page = 1;
    }

    CurrentPage = page;

    List<Observation> observations = await _observationRepository.GetAllObservationsAsync();

    if (taxon.HasValue)
    {
        Taxon? selectedTaxon = await _taxonRepository.GetTaxonAsync(taxon.Value);

        if (selectedTaxon == null)
        {
            return NotFound();
        }

        observations = _taxonFilterService.Filter(
            selectedTaxon,
            observations);
    }

    int totalObservations = observations.Count;
    int observationsToSkip = (page - 1) * _observationRepository.PageSize;

    observations = observations
        .OrderByDescending(o => o.TimeStamp)
        .Skip(observationsToSkip)
        .Take(_observationRepository.PageSize)
        .ToList();

    Observations = observations
        .Select(o => new ObservationViewModel(
            o.PostId,
            o.Author.Name,
            o.Text,
            o.TimeStamp.ToString("MM/dd/yy H:mm:ss"),
            o.PictureId))
        .ToList();

    int observationsShownSoFar =
        CurrentPage * _observationRepository.PageSize;

    HasNextPage = observationsShownSoFar < totalObservations;

    Taxons = await _taxonRepository.GetTaxonsWithNamesAsync();

    return Page();
}

public async Task<IActionResult> OnPostAsync()
{
    Picture? picture = null;

    if (PictureFile != null)
    {
        picture = await PictureUpload.ReadAsync(PictureFile);

        if (picture == null)
        {
            ModelState.AddModelError(nameof(PictureFile), PictureUpload.ErrorMessage);
        }

        string[] allowedLicenses =
        {
            "CC BY 4.0",
            "CC BY-SA 4.0",
            "CC BY-ND 4.0",
            "CC BY-NC 4.0",
            "CC BY-NC-SA 4.0",
            "CC BY-NC-ND 4.0"
        };

        if (!allowedLicenses.Contains(PictureLicense))
        {
            ModelState.AddModelError(nameof(PictureLicense),
                "Please select a valid license.");
        }

        if (picture != null && allowedLicenses.Contains(PictureLicense))
        {
            picture.License = PictureLicense;
        }
    }

    // Prevent empty observations from being submitted and can't be more than set limit
    if (!ModelState.IsValid)
{
    Taxons = await _taxonRepository.GetTaxonsWithNamesAsync();
    return Page();
}

    // Check that the user is logged in
    if (User.Identity?.Name == null)
    {
        return Unauthorized();
    }

    // Find the author
    Author? author = await _authorRepository.GetAuthorByEmailAsync(User.Identity.Name);

    if (author == null)
    {
        return Unauthorized();
    }

    // Find the selected taxon
    Taxon? taxon = await _taxonRepository.GetTaxonAsync(TaxonId);

    if (taxon == null)
    {
        return BadRequest();
    }

    // Create the observation
    Observation observation = new Observation
    {
        AuthorId = author.AuthorId,
        TaxonId = taxon.TaxonId,
        Text = ObservationText,
        TimeStamp = DateTime.UtcNow,
        Picture = picture
    };

    await _observationRepository.AddObservationAsync(observation);

    return RedirectToPage();
}
}
