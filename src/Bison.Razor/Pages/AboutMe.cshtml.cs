
using Bison.Infrastructure.Data;
using Bison.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Pages;

[Authorize]
public class AboutMeModel : PageModel
{
    private readonly BisonDBContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";

    public Author? Author { get; set; }

    public List<Observation> Observations { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
    public List<Proposal> Proposals { get; set; } = new();

    public AboutMeModel(
        BisonDBContext db,
        UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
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
}
