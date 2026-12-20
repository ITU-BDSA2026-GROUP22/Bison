using Bison.Core.Repositories;
using Bison.Infrastructure.Repositories;
using Bison.Razor.Achievements;
using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

public class FixedProgressAchievement : IAchievement {
    private readonly int _current;
    private readonly int _required;
    private readonly string _group;

    public FixedProgressAchievement(int current, int required) {
        _current = current;
        _required = required;
        _group = "Test group";
    }

    public FixedProgressAchievement(int current, int required, string group) {
        _current = current;
        _required = required;
        _group = group;
    }

    public string Group {
        get {
            return _group;
        }
    }

    public string Title => "Test achievement";
    public string Description => "Used only in tests";

    public string IconPath {
        get {
            return "icon.png";
        }
    }

    public string? SeenAuthorName { get; private set; }

    public Task<AchievementProgress> GetProgressAsync(AchievementContext context) {
        SeenAuthorName = context.AuthorName;
        AchievementProgress progress = new AchievementProgress(_current, _required);
        return Task.FromResult(progress);
    }
}

public class AchievementServiceTests : IDisposable {
    private readonly string _databasePath;
    private readonly BisonDBContext _db;
    private readonly AuthorRepository _authorRepository;
    private readonly ObservationRepository _observationRepository;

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

        _authorRepository = new AuthorRepository(_db);
        _observationRepository = new ObservationRepository(_db);
    }

    public void Dispose() {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    private AchievementService CreateService(List<IAchievement> achievements) {
        return new AchievementService(_authorRepository, _observationRepository, new ProposalRepository(_db), new CommentRepository(_db), achievements);
    }

    [Fact]
    public async Task NoAchievementsGivesEmptyList() {
        AchievementService service = CreateService(new List<IAchievement>());

        List<AchievementStatus> statuses = await service.GetAchievementsForAuthorAsync("Alice");

        Assert.Empty(statuses);
    }

    [Fact]
    public async Task UnknownAuthorGivesEmptyList() {
        List<IAchievement> achievements = new List<IAchievement> { new FixedProgressAchievement(5, 1) };
        AchievementService service = CreateService(achievements);

        List<AchievementStatus> statuses = await service.GetAchievementsForAuthorAsync("Nobody");

        Assert.Empty(statuses);
    }

    [Fact]
    public async Task ReachedProgressIsUnlocked() {
        List<IAchievement> achievements = new List<IAchievement> { new FixedProgressAchievement(3, 3) };
        AchievementService service = CreateService(achievements);

        List<AchievementStatus> statuses = await service.GetAchievementsForAuthorAsync("Alice");

        Assert.Single(statuses);
        Assert.True(statuses[0].Progress.IsUnlocked);
    }

    [Fact]
    public async Task UnreachedProgressIsLocked() {
        List<IAchievement> achievements = new List<IAchievement> { new FixedProgressAchievement(2, 3) };
        AchievementService service = CreateService(achievements);

        List<AchievementStatus> statuses = await service.GetAchievementsForAuthorAsync("Alice");

        Assert.Single(statuses);
        Assert.False(statuses[0].Progress.IsUnlocked);
        Assert.Equal(2, statuses[0].Progress.Current);
        Assert.Equal(3, statuses[0].Progress.Required);
    }

    [Fact]
    public async Task AchievementReceivesTheAuthorInItsContext() {
        FixedProgressAchievement achievement = new FixedProgressAchievement(0, 1);
        AchievementService service = CreateService(new List<IAchievement> { achievement });

        await service.GetAchievementsForAuthorAsync("Alice");

        Assert.Equal("Alice", achievement.SeenAuthorName);
    }

    [Fact]
    public async Task AchievementsWithTheSameGroupAreGroupedTogether() {
        List<IAchievement> achievements = new List<IAchievement> {
            new FixedProgressAchievement(1, 1, "First"),
            new FixedProgressAchievement(1, 1, "Second"),
            new FixedProgressAchievement(1, 5, "First")
        };
        AchievementService service = CreateService(achievements);

        List<AchievementGroup> groups = await service.GetAchievementGroupsForAuthorAsync("Alice");

        Assert.Equal(2, groups.Count);
        Assert.Equal("First", groups[0].Name);
        Assert.Equal(2, groups[0].Tiers.Count);
        Assert.Equal("Second", groups[1].Name);
        Assert.Single(groups[1].Tiers);
    }

    [Fact]
    public async Task TiersAfterTheFirstLockedTierAreHidden() {
        List<IAchievement> achievements = new List<IAchievement> {
            new FixedProgressAchievement(10, 1, "Tiered"),
            new FixedProgressAchievement(10, 10, "Tiered"),
            new FixedProgressAchievement(10, 100, "Tiered"),
            new FixedProgressAchievement(10, 1000, "Tiered")
        };
        AchievementService service = CreateService(achievements);

        List<AchievementGroup> groups = await service.GetAchievementGroupsForAuthorAsync("Alice");

        Assert.Equal(3, groups[0].VisibleTiers.Count);
        Assert.False(groups[0].VisibleTiers[2].Progress.IsUnlocked);
        Assert.Equal(1, groups[0].HiddenTierCount);
    }

    [Fact]
    public async Task AllTiersAreVisibleWhenAllAreUnlocked() {
        List<IAchievement> achievements = new List<IAchievement> {
            new FixedProgressAchievement(10, 1, "Tiered"),
            new FixedProgressAchievement(10, 10, "Tiered")
        };
        AchievementService service = CreateService(achievements);

        List<AchievementGroup> groups = await service.GetAchievementGroupsForAuthorAsync("Alice");

        Assert.Equal(2, groups[0].VisibleTiers.Count);
        Assert.Equal(0, groups[0].HiddenTierCount);
    }
}
