
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Bison.Infrastructure.Data;
using Bison.Core.DTOs;
using Bison.Core.Models;

using Bison.Core.Repositories;

namespace Bison.Razor.Pages;

public class ObservationModel : PageModel
{
    private readonly IObservationRepository _observationRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ITaxonRepository _taxonRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly IProposalRepository _proposalRepository;

    [BindProperty]
    [StringLength(500)]
    public string CommentText { get; set; } = "";
    public List<CommentDTO> Comments { get; set; } = new();

    [BindProperty]
    public int ProposalTaxonId { get; set; }
    public List<Taxon> Taxons { get; set; } = new();
    public List<ProposalDTO> Proposals { get; set; } = new();

    public ObservationDTO? Observation { get; set; }
    public ObservationModel(IObservationRepository observationRepository, IAuthorRepository authorRepository, ITaxonRepository taxonRepository, ICommentRepository commentRepository, IProposalRepository proposalRepository)
    {
        _observationRepository = observationRepository;
        _authorRepository = authorRepository;
        _taxonRepository = taxonRepository;
        _commentRepository = commentRepository;
        _proposalRepository = proposalRepository;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Observation? observation = await _observationRepository.GetObservationAsync(id);

        if (observation == null)
        {
            return NotFound();
        }

        Observation = new ObservationDTO
        {
            ID = observation.PostId,
            Username = observation.Author.Name,
            Text = observation.Text,
            PubDate = new DateTimeOffset(observation.TimeStamp).ToUnixTimeSeconds(),
            PictureId = observation.PictureId,
            PictureLicense = observation.Picture?.License
        };

        Comments = observation.Comments.Select(comment => new CommentDTO
        {
            Author = comment.Author.Name,
            Message = comment.Text,
            Timestamp = new DateTimeOffset(comment.TimeStamp).ToUnixTimeSeconds()
        }).ToList();

        Proposals = observation.Proposals.Select(proposal => new ProposalDTO
        {
            Author = proposal.Author.Name,
            TaxonId = proposal.TaxonId.ToString(),
            Timestamp = new DateTimeOffset(proposal.TimeStamp).ToUnixTimeSeconds()
        }).ToList();

        Taxons = await _taxonRepository.GetTaxonsWithNamesAsync();

        return Page();
    }

    public string FormatDate(long timestamp)
    {
        DateTimeOffset date = DateTimeOffset.FromUnixTimeSeconds(timestamp);
        return date.UtcDateTime.ToString("dd/MM/yyyy HH:mm");
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (string.IsNullOrWhiteSpace(CommentText))
        {
            ModelState.AddModelError(nameof(CommentText), "A comment is required.");
            return await OnGetAsync(id);
        }

        if (User.Identity?.Name == null)
        {
            return Unauthorized();
        }

        Author? author = await _authorRepository.GetAuthorByEmailAsync(User.Identity.Name);

        if (author == null)
        {
            return Unauthorized();
        }

        Observation? observation = await _observationRepository.GetObservationAsync(id);

        if (observation == null)
        {
            return NotFound();
        }

        Comment comment = new Comment
        {
            AuthorId = author.AuthorId,
            ObservationId  = observation.PostId,
            Text = CommentText,
            TimeStamp = DateTime.UtcNow
        };

        await _commentRepository.AddCommentAsync(comment);

        return RedirectToPage("/Observation", new { id });
    }

    public async Task<IActionResult> OnPostProposalAsync(int id)
    {
        if (ProposalTaxonId <= 0)
        {
            ModelState.AddModelError(nameof(ProposalTaxonId), "Please select a taxon.");
            return await OnGetAsync(id);
        }

        if (User.Identity?.Name == null)
        {
            return Unauthorized();
        }

        Author? author = await _authorRepository.GetAuthorByEmailAsync(User.Identity.Name);

        if (author == null)
        {
            return Unauthorized();
        }

        Observation? observation = await _observationRepository.GetObservationAsync(id);

        if (observation == null)
        {
            return NotFound();
        }

        Taxon? taxon = await _taxonRepository.GetTaxonAsync(ProposalTaxonId);

        if (taxon == null || string.IsNullOrWhiteSpace(taxon.VernacularName))
        {
            return BadRequest();
        }

        Proposal proposal = new Proposal
        {
            AuthorId = author.AuthorId,
            ObservationId = observation.PostId,
            TaxonId = taxon.TaxonId,
            TimeStamp = DateTime.UtcNow
        };

        await _proposalRepository.AddProposalAsync(proposal);

        return RedirectToPage("/Observation", new { id });
    }

}
