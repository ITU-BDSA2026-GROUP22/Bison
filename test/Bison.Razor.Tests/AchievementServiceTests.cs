using Bison.Razor.Achievements;
using Bison.Razor.Data;
using Bison.Razor.Models;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

public class FixedProgressAchievement : IAchievement {
    private readonly int _current;
    private readonly int _required;

    public FixedProgressAchievement(int current, int required) {
        _current = current;
        _required = required;
    }

    public string Title => "Test achievement";
    public string Description => "Used only in tests";

    public string? SeenAuthorName { get; private set; }

    public AchievementProgress GetProgress(AchievementContext context) {
        SeenAuthorName = context.AuthorName;
        return new AchievementProgress(_current, _required);
    }
}

public class AchievementServiceTests : IDisposable {
    private readonly string _databasePath;
    private readonly BisonDBContext _db;

    public AchievementServiceTests() {
        _databasePath = EFTestDatabase.CreatePath();

        DbContextOptions<BisonDBContext> options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite("Data Source=" + _databasePath)
            .Options;

        _db = new BisonDBContext(options);
        _db.Database.EnsureCreated();

        Author author = new Author { Name = "Alice", Email = "alice@example.com" };
        _db.Authors.Add(author);
        _db.SaveChanges();
    }

    public void Dispose() {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    [Fact]
    public void NoAchievementsGivesEmptyList() {
        AchievementService service = new AchievementService(_db, new List<IAchievement>());

        List<AchievementStatus> statuses = service.GetAchievementsForAuthor("Alice");

        Assert.Empty(statuses);
    }

    [Fact]
    public void UnknownAuthorGivesEmptyList() {
        List<IAchievement> achievements = new List<IAchievement> { new FixedProgressAchievement(5, 1) };
        AchievementService service = new AchievementService(_db, achievements);

        List<AchievementStatus> statuses = service.GetAchievementsForAuthor("Nobody");

        Assert.Empty(statuses);
    }

    [Fact]
    public void ReachedProgressIsUnlocked() {
        List<IAchievement> achievements = new List<IAchievement> { new FixedProgressAchievement(3, 3) };
        AchievementService service = new AchievementService(_db, achievements);

        List<AchievementStatus> statuses = service.GetAchievementsForAuthor("Alice");

        Assert.Single(statuses);
        Assert.True(statuses[0].Progress.IsUnlocked);
    }

    [Fact]
    public void UnreachedProgressIsLocked() {
        List<IAchievement> achievements = new List<IAchievement> { new FixedProgressAchievement(2, 3) };
        AchievementService service = new AchievementService(_db, achievements);

        List<AchievementStatus> statuses = service.GetAchievementsForAuthor("Alice");

        Assert.Single(statuses);
        Assert.False(statuses[0].Progress.IsUnlocked);
        Assert.Equal(2, statuses[0].Progress.Current);
        Assert.Equal(3, statuses[0].Progress.Required);
    }

    [Fact]
    public void AchievementReceivesTheAuthorInItsContext() {
        FixedProgressAchievement achievement = new FixedProgressAchievement(0, 1);
        AchievementService service = new AchievementService(_db, new List<IAchievement> { achievement });

        service.GetAchievementsForAuthor("Alice");

        Assert.Equal("Alice", achievement.SeenAuthorName);
    }
}
