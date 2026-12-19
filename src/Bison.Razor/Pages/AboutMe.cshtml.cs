

using Bison.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Microsoft.AspNetCore.Mvc;
using Bison.Core.Repositories;

namespace Bison.Razor.Pages;

[Authorize]
public class AboutMeModel : PageModel
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ICommentRepository _commentRepository;
    private readonly IProposalRepository _proposalRepository;


    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";

    public Author? Author { get; set; }

    public List<Observation> Observations { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
    public List<Proposal> Proposals { get; set; } = new();

    public AboutMeModel(
        IAuthorRepository authorRepository,
        IObservationRepository observationRepository,
        ICommentRepository commentRepository,
        IProposalRepository proposalRepository,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
        {
            _authorRepository = authorRepository;
            _observationRepository = observationRepository;
            _commentRepository = commentRepository;
            _proposalRepository = proposalRepository;
            _userManager = userManager;
            _signInManager = signInManager;
        }

    public async Task OnGetAsync()
    {
        IdentityUser? user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return;
        }

        UserName = user.UserName ?? "";
        Email = user.Email ?? "";

        // Find the corresponding Bison author.
        Author = await _authorRepository.GetAuthorByEmailAsync(Email);

        if (Author == null)
        {
            return;
        }

        Observations = await _observationRepository.GetObservationsByAuthorIdAsync(Author.AuthorId);
        Comments = await _commentRepository.GetCommentsByAuthorIdAsync(Author.AuthorId);
        Proposals = await _proposalRepository.GetProposalsByAuthorIdAsync(Author.AuthorId);
    }

    [BindProperty]
    public bool? KeepObservations { get; set; }

    public async Task<IActionResult> OnPostForgetMeAsync()
    {
        IdentityUser? user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        if (KeepObservations == null)
        {
            ModelState.AddModelError(
                nameof(KeepObservations),
                "Please choose whether to keep your observations.");

            return Page();
        }

        // Delete the Bison data first. If deleting the login fails afterwards,
        // the user can still log in and press "Forget me" again.
        Author? author = await _authorRepository.GetAuthorByEmailAsync(user.Email ?? "");

        if (author != null)
        {
            await _authorRepository.ForgetAuthorAsync(author.AuthorId, KeepObservations == true);
        }

        // Delete the user's ASP.NET Identity account.
        IdentityResult result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        // Log the user out.
        await _signInManager.SignOutAsync();

        return RedirectToPage("/Public");
    }
}
