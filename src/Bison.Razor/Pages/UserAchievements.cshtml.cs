using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Razor.Achievements;

namespace Bison.Razor.Pages;

public class UserAchievementsModel : PageModel
{
    private readonly AchievementService _achievementService;
    public string Author { get; set; } = "";
    public List<AchievementStatus> Achievements { get; set; } = new List<AchievementStatus>();

    public UserAchievementsModel(AchievementService achievementService)
    {
        _achievementService = achievementService;
    }

    public async Task<ActionResult> OnGetAsync(string author)
    {
        Author = author;
        Achievements = await _achievementService.GetAchievementsForAuthorAsync(author);
        return Page();
    }
}
