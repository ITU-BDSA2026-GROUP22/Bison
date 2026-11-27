using Bison.Razor.Data;

namespace Bison.Razor.Achievements;

public class AchievementContext
{
    public int AuthorId { get; }
    public string AuthorName { get; }
    public BisonDBContext Database { get; }

    public AchievementContext(int authorId, string authorName, BisonDBContext database)
    {
        AuthorId = authorId;
        AuthorName = authorName;
        Database = database;
    }
}
