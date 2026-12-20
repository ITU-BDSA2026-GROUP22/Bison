using Bison.Core.Repositories;
using Bison.Infrastructure.Repositories;
using Bison.Razor.Achievements;
using Bison.Infrastructure.Data;
using Bison.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bison.Razor.Tests;

public class AchievementTests : IDisposable {
    private readonly BisonDBContext _db;
    private readonly Author _author;
    private readonly Author _otherAuthor;
    private readonly Taxon _taxon;

    public AchievementTests() {
        DbContextOptions<BisonDBContext> options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite("Data Source=" + EFTestDatabase.CreatePath())
            .Options;

        _db = new BisonDBContext(options);
        _db.Database.EnsureCreated();

        _author = new Author { Name = "Alice", Email = "alice@example.com" };
        _otherAuthor = new Author { Name = "Bob", Email = "bob@example.com" };
        _taxon = new Taxon { dwc_TaxonID = "test-taxon" };

        _db.Authors.Add(_author);
        _db.Authors.Add(_otherAuthor);
        _db.Taxons.Add(_taxon);
        _db.SaveChanges();
    }

    public void Dispose() {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    private AchievementContext ContextFor(Author author) {
        ObservationRepository observationRepository = new ObservationRepository(_db);
        return new AchievementContext(author.AuthorId, author.Name, observationRepository, new ProposalRepository(_db), new CommentRepository(_db));
    }

    private Observation AddObservation(Author author) {
        Observation observation = new Observation {
            Text = "Observation",
            TimeStamp = DateTime.UtcNow,
            Author = author,
            Taxon = _taxon
        };
        _db.Observations.Add(observation);
        _db.SaveChanges();
        return observation;
    }

    private void AddObservations(Author author, int amount) {
        for (int index = 0; index < amount; index++) {
            AddObservation(author);
        }
    }

    private void AddProposals(Author author, int amount) {
        Observation observation = AddObservation(_otherAuthor);

        for (int index = 0; index < amount; index++) {
            Proposal proposal = new Proposal {
                Text = "Proposal",
                TimeStamp = DateTime.UtcNow,
                Author = author,
                Observation = observation,
                Taxon = _taxon
            };
            _db.Proposals.Add(proposal);
        }

        _db.SaveChanges();
    }

    [Fact]
    public async Task ScoutIsLockedBelowRequiredObservations() {
        AddObservations(_author, 2);
        ScoutAchievement achievement = new ScoutAchievement("Test", 3, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.False(progress.IsUnlocked);
        Assert.Equal(2, progress.Current);
        Assert.Equal(3, progress.Required);
    }

    [Fact]
    public async Task ScoutUnlocksAtRequiredObservations() {
        AddObservations(_author, 3);
        ScoutAchievement achievement = new ScoutAchievement("Test", 3, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.True(progress.IsUnlocked);
    }

    [Fact]
    public async Task ScoutIgnoresOtherAuthorsObservations() {
        AddObservations(_otherAuthor, 3);
        ScoutAchievement achievement = new ScoutAchievement("Test", 3, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.False(progress.IsUnlocked);
        Assert.Equal(0, progress.Current);
    }

    [Fact]
    public async Task OrnithologistIsLockedBelowRequiredProposals() {
        AddProposals(_author, 2);
        OrnithologistAchievement achievement = new OrnithologistAchievement("Test", 3, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.False(progress.IsUnlocked);
        Assert.Equal(2, progress.Current);
        Assert.Equal(3, progress.Required);
    }

    [Fact]
    public async Task OrnithologistUnlocksAtRequiredProposals() {
        AddProposals(_author, 3);
        OrnithologistAchievement achievement = new OrnithologistAchievement("Test", 3, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.True(progress.IsUnlocked);
    }

    [Fact]
    public async Task OrnithologistIgnoresOtherAuthorsProposals() {
        AddProposals(_otherAuthor, 3);
        OrnithologistAchievement achievement = new OrnithologistAchievement("Test", 3, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.False(progress.IsUnlocked);
        Assert.Equal(0, progress.Current);
    }

    [Fact]
    public void ScoutTitleAndDescriptionUseTierAndCount() {
        ScoutAchievement achievement = new ScoutAchievement("Expert", 1000, "icon.png");

        Assert.Equal("Expert scout", achievement.Title);
        Assert.Equal("Post 1000 observations", achievement.Description);
    }

    [Fact]
    public void ScoutDescriptionIsSingularForOne() {
        ScoutAchievement achievement = new ScoutAchievement("Novice", 1, "icon.png");

        Assert.Equal("Post 1 observation", achievement.Description);
    }

    [Fact]
    public void OrnithologistTitleAndDescriptionUseTierAndCount() {
        OrnithologistAchievement achievement = new OrnithologistAchievement("Master", 10000, "icon.png");

        Assert.Equal("Master ornithologist", achievement.Title);
        Assert.Equal("Post 10000 proposals", achievement.Description);
    }

    [Fact]
    public void OrnithologistDescriptionIsSingularForOne() {
        OrnithologistAchievement achievement = new OrnithologistAchievement("Novice", 1, "icon.png");

        Assert.Equal("Post 1 proposal", achievement.Description);
    }

    [Fact]
    public void AchievementListRegistersAllTiersInOrder() {
        ServiceCollection services = new ServiceCollection();
        AchievementList.Register(services);
        ServiceProvider provider = services.BuildServiceProvider();

        IEnumerable<IAchievement> achievements = provider.GetServices<IAchievement>();

        List<string> titles = new List<string>();
        List<string> descriptions = new List<string>();
        foreach (IAchievement achievement in achievements) {
            titles.Add(achievement.Title);
            descriptions.Add(achievement.Description);
        }

        List<string> expectedTitles = new List<string> {
            "Novice scout",
            "Apprentice scout",
            "Journeyman scout",
            "Expert scout",
            "Master scout",
            "Novice ornithologist",
            "Apprentice ornithologist",
            "Journeyman ornithologist",
            "Expert ornithologist",
            "Master ornithologist",
            "Chatterbox",
            "Photographer",
            "Explorer"
        };
        List<string> expectedDescriptions = new List<string> {
            "Post 1 observation",
            "Post 10 observations",
            "Post 100 observations",
            "Post 1000 observations",
            "Post 10000 observations",
            "Post 1 proposal",
            "Post 10 proposals",
            "Post 100 proposals",
            "Post 1000 proposals",
            "Post 10000 proposals",
            "Post your first comment",
            "Post an observation with a picture",
            "Observe 5 different species"
        };

        Assert.Equal(expectedTitles, titles);
        Assert.Equal(expectedDescriptions, descriptions);
    }

    [Fact]
    public async Task ChatterboxUnlocksAfterOneComment() {
        Observation observation = AddObservation(_otherAuthor);
        Comment comment = new Comment {
            Text = "Comment",
            TimeStamp = DateTime.UtcNow,
            Author = _author,
            Observation = observation
        };
        _db.Comments.Add(comment);
        _db.SaveChanges();
        FirstCommentAchievement achievement = new FirstCommentAchievement("icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.True(progress.IsUnlocked);
    }

    [Fact]
    public async Task ChatterboxIsLockedWithoutComments() {
        FirstCommentAchievement achievement = new FirstCommentAchievement("icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.False(progress.IsUnlocked);
    }

    [Fact]
    public async Task PhotographerOnlyCountsObservationsWithPictures() {
        AddObservations(_author, 3);
        FirstPictureAchievement achievement = new FirstPictureAchievement("icon.png");

        AchievementProgress progressWithoutPicture = await achievement.GetProgressAsync(ContextFor(_author));

        Observation observation = AddObservation(_author);
        Picture picture = new Picture { ContentType = "image/png", License = "CC0" };
        observation.Picture = picture;
        _db.SaveChanges();

        AchievementProgress progressWithPicture = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.False(progressWithoutPicture.IsUnlocked);
        Assert.True(progressWithPicture.IsUnlocked);
    }

    [Fact]
    public async Task ExplorerCountsDifferentSpeciesOnlyOnce() {
        AddObservations(_author, 3);
        Taxon otherTaxon = new Taxon { dwc_TaxonID = "other-taxon" };
        _db.Taxons.Add(otherTaxon);
        Observation observation = new Observation {
            Text = "Observation",
            TimeStamp = DateTime.UtcNow,
            Author = _author,
            Taxon = otherTaxon
        };
        _db.Observations.Add(observation);
        _db.SaveChanges();
        ExplorerAchievement achievement = new ExplorerAchievement(2, "icon.png");

        AchievementProgress progress = await achievement.GetProgressAsync(ContextFor(_author));

        Assert.Equal(2, progress.Current);
        Assert.True(progress.IsUnlocked);
    }
}
