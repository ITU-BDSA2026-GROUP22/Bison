using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Razor.Achievements;

namespace Bison.Razor.Pages;

public class UserAchievementsModel : PageModel
{
    private readonly AchievementService _achievementService;
    public string Author { get; set; } = "";
    public List<AchievementGroup> Groups { get; set; } = new List<AchievementGroup>();

    public UserAchievementsModel(AchievementService achievementService)
    {
        _achievementService = achievementService;
    }

    public async Task<ActionResult> OnGetAsync(string author)
    {
        Author = author;
        Groups = await _achievementService.GetAchievementGroupsForAuthorAsync(author);
        return Page();
    }
}
