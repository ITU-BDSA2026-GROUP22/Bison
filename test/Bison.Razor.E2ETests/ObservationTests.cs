using Microsoft.Playwright;

namespace Bison.Razor.E2ETests;

// These tests are to check what users can see in the browser
[Collection("Bison app")]
public class ObservationUiTests
{
    private BisonAppFixture app;

    public ObservationUiTests(BisonAppFixture app)
    {
        this.app = app;
    }

    [Fact]
    public async Task ObservationBoxIsNotShownBeforeLoggingIn()
    {
        IPage page = await app.NewPageAsync();

        await page.GotoAsync("/");

        await Assertions.Expect(page.Locator(".observationbox")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task ObservationBoxIsShownAfterLoggingIn()
    {
        IPage page = await app.NewPageAsync();

        await LogIn(page, "edka@itu.dk", "123456");

        await Assertions.Expect(page.Locator(".observationbox")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task ObservationBoxIsGoneAfterLoggingOut()
    {
        IPage page = await app.NewPageAsync();
        await LogIn(page, "edka@itu.dk", "123456");

        await page.GetByText("Logout").ClickAsync();

        await Assertions.Expect(page.GetByText("Login")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator(".observationbox")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task ObservationBoxGreetsTheLoggedInUser()
    {
        IPage page = await app.NewPageAsync();

        await LogIn(page, "debloh@itu.dk", "password");

        await Assertions.Expect(page.Locator(".observationbox")).ToContainTextAsync("What did you see, debloh@itu.dk?");
    }

    [Fact]
    public async Task ObservationBoxHasAllTheFields()
    {
        IPage page = await app.NewPageAsync();

        await LogIn(page, "edka@itu.dk", "123456");

        await Assertions.Expect(page.GetByLabel("Observation text")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByLabel("Species")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByLabel("Picture")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator("input[value='Observe']")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task SpeciesDropdownContainsSpeciesFromTheTaxonomy()
    {
        IPage page = await app.NewPageAsync();

        await LogIn(page, "edka@itu.dk", "123456");

        //tester Skarv her fordi det i data
        await Assertions.Expect(page.GetByLabel("Species")).ToContainTextAsync("Skarv");
    }

    [Fact]
    public async Task ObservationTextFieldAllowsAtMost500Characters()
    {
        IPage page = await app.NewPageAsync();

        await LogIn(page, "edka@itu.dk", "123456");

        //turns [StringLength(500)] into maxlength="500"
        await Assertions.Expect(page.GetByLabel("Observation text")).ToHaveAttributeAsync("maxlength", "500");
    }

    [Fact]
    public async Task NewObservationIsShownAtTheTopOfThePublicTimeline()
    {
        IPage page = await app.NewPageAsync();
        string observationText = "I saw a bison " + Guid.NewGuid();
        await LogIn(page, "edka@itu.dk", "123456");

        await page.GetByLabel("Observation text").FillAsync(observationText);
        await page.Locator("input[value='Observe']").ClickAsync();

        ILocator firstObservation = page.Locator("#messagelist li").First;
        await Assertions.Expect(firstObservation).ToContainTextAsync(observationText);
        await Assertions.Expect(firstObservation).ToContainTextAsync("edka@itu.dk");
    }

    [Fact]
    public async Task NewObservationIsShownOnMyObservationsPage()
    {
        IPage page = await app.NewPageAsync();
        string observationText = "I saw a heron " + Guid.NewGuid();
        await LogIn(page, "edka@itu.dk", "123456");

        await page.GetByLabel("Observation text").FillAsync(observationText);
        await page.Locator("input[value='Observe']").ClickAsync();
        await page.GetByText("My Observations").ClickAsync();

        await Assertions.Expect(page.Locator("h2")).ToContainTextAsync("edka@itu.dk's Observations");
        await Assertions.Expect(page.Locator("#messagelist")).ToContainTextAsync(observationText);
    }

    [Fact]
    public async Task RefreshingThePageDoesNotPostTheObservationTwice()
    {
        IPage page = await app.NewPageAsync();
        string observationText = "Only once " + Guid.NewGuid();
        await LogIn(page, "edka@itu.dk", "123456");

        await page.GetByLabel("Observation text").FillAsync(observationText);
        await page.Locator("input[value='Observe']").ClickAsync();
        await Assertions.Expect(page.Locator("#messagelist")).ToContainTextAsync(observationText);

        await page.ReloadAsync();

        ILocator sameObservation = page.Locator("#messagelist li", new PageLocatorOptions { HasText = observationText });
        await Assertions.Expect(sameObservation).ToHaveCountAsync(1);
    }

    private async Task LogIn(IPage page, string email, string password)
    {
        await page.GotoAsync("/Identity/Account/Login");
        await page.Locator("#Input_Email").FillAsync(email);
        await page.Locator("#Input_Password").FillAsync(password);
        await page.Locator("#login-submit").ClickAsync();

        //wait for login
        await Assertions.Expect(page.GetByText("Logout")).ToBeVisibleAsync();
    }
}