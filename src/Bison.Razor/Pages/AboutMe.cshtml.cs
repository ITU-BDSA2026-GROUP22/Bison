
using Bison.Infrastructure.Data;
using Bison.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Bison.Razor.Pages;

[Authorize]
public class AboutMeModel : PageModel
{
    private readonly BisonDBContext _db;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";

    public Author? Author { get; set; }

    public List<Observation> Observations { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
    public List<Proposal> Proposals { get; set; } = new();

    public AboutMeModel(
        BisonDBContext db,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
        {
            _db = db;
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
        Author = await _db.Authors.FirstOrDefaultAsync(a => a.Email == Email);

        if (Author == null)
        {
            return;
        }

        int authorId = Author.AuthorId;

        // Retrieve all observations created by this author.
        Observations = await _db.Observations
            .Include(o => o.Taxon)
            .Where(o => o.AuthorId == authorId)
            .OrderByDescending(o => o.TimeStamp)
            .ToListAsync();

        // Retrieve all comments created by this author.
        Comments = await _db.Comments
            .Where(c => c.AuthorId == authorId)
            .OrderByDescending(c => c.TimeStamp)
            .ToListAsync();

        // Retrieve all proposals created by this author.
        Proposals = await _db.Proposals
            .Include(p => p.Taxon)
            .Where(p => p.AuthorId == authorId)
            .OrderByDescending(p => p.TimeStamp)
            .ToListAsync();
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

        await using var transaction = await _db.Database.BeginTransactionAsync();

        Author? author = await _db.Authors
            .FirstOrDefaultAsync(a => a.Email == user.Email);

        if (author != null)
        {
            int authorId = author.AuthorId;

            // Delete comments and proposals created by this user.
            var comments = await _db.Comments.Where(c => c.AuthorId == authorId).ToListAsync();

            var proposals = await _db.Proposals.Where(p => p.AuthorId == authorId).ToListAsync();

            _db.Comments.RemoveRange(comments);
            _db.Proposals.RemoveRange(proposals);

            if (KeepObservations == true)
            {
                // Keep observations, but anonymize their author.
                author.Name = "Deleted user";
                author.Email = $"deleted-{authorId}@deleted.local";
            }
            else
            {
                // Delete the user's observations as well.
                var observations = await _db.Observations.Where(o => o.AuthorId == authorId).ToListAsync();

                _db.Observations.RemoveRange(observations);
                _db.Authors.Remove(author);
            }
        }

        await _db.SaveChangesAsync();

        // Delete the user's ASP.NET Identity account.
        IdentityResult result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        await transaction.CommitAsync();

        // Log the user out.
        await _signInManager.SignOutAsync();

        return RedirectToPage("/Public");
    }
}
