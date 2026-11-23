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