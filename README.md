# Bison
## 1. About this project
This is the "Bison" project, made by Group 22, at the IT University of Copenhagen, for BDSA 2026. 

## 2. Link to the live site
https://bdsa2026group22bison.azurewebsites.net/

## 3. Where to find the written report and the retired CLI version
- The report is in [docs/report.md](docs/report.md)
- The retired CLI version is on the bison_cli branch.

## 4. How to run the app locally
Bison runs locally with the .NET 8 SDK and git. No database server or extra tools are needed. Follow the steps in order; each one says what you should see.
 
1. **Install the prerequisites.** Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and git.
 
    *You should see:* `dotnet --version` prints a version starting with `8.`
 
2. **Clone the repository.**
 
    ```bash
    git clone https://github.com/ITU-BDSA2026-GROUP22/Bison.git
    cd Bison
    ```
 
    *You should see:* a folder containing `Bison.sln`, `src/` and `test/`.
 
3. **Run the application.**
 
    ```bash
    dotnet run --project src/Bison.Razor
    ```
 
    *You should see:* the packages restore and the project builds, then the console prints `Now listening on: http://localhost:5273`. On first start, the app creates `bison.db` in `src/Bison.Razor` and seeds it with example authors, taxa and observations.
 
4. **Open the app.** Go to <http://localhost:5273> in a browser.
 
    *You should see:* the public timeline with the seeded observations, 32 per page, newest first. There is no observation box, because you are not logged in.
 
5. **Log in.** Click *Login* and use one of the seeded users:
 
    | Email         | Password   |
    |---------------|------------|
    | edka@itu.dk   | `123456`   |
    | debloh@itu.dk | `password` |
 
    *You should see:* a greeting and an observation box at the top of the front page. You can now post observations, attach pictures and view your achievements.
 
6. **Stop the app** with `Ctrl+C` in the terminal.

## 5. How to run the tests

You can run all the tests with a single command from the root of the repository. Our tests are split into two projects: one for unit and integration tests, and one for end-to-end tests that use a real browser. 
 
### Running all tests
 
```bash
dotnet test Bison.sln
```
 
The first run takes longer, because the end-to-end tests download Chromium through Playwright. Port 5299 must be free, since the end-to-end tests start the app there.
 
### Bison.Razor.Tests
 
```bash
dotnet test test/Bison.Razor.Tests
```
 
This project holds the unit and integration tests and needs nothing beyond the .NET 8 SDK. Each test that needs a database creates its own temporary one, so your local `bison.db` is never touched. Some tests start the whole app inside the test process and send real web requests to it, so no browser or open port is needed.
 
### Bison.Razor.E2ETests
 
```bash
dotnet test test/Bison.Razor.E2ETests
```
 
This project holds the end-to-end tests. `BisonAppFixture` starts the real app with `dotnet run` on `http://localhost:5299`, using a temporary database. It installs Chromium through Playwright and drives the browser like a user. After the tests, the database is deleted and the app is stopped.
 
On some Linux distributions, Chromium needs additional system libraries. If the browser fails to start, see Playwright's [system requirements](https://playwright.dev/dotnet/docs/intro#system-requirements), or run the following after building the project:
 
```bash
pwsh test/Bison.Razor.E2ETests/bin/Debug/net8.0/playwright.ps1 install --with-deps chromium
```