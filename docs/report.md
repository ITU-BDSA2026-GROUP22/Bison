---
title: Bison Project Report
subtitle: ITU BDSA 2026 Group 22
author:
- "Alexander Deng Kledal <aldk@itu.dk> github:Derpy-UwU"
- "Lars Schott Jantzen <ljan@itu.dk> github:Larzzer"
- "Hai Long Tony Ni <hain@itu.dk> github:AnimeNerd445"
- "Sebastian Lind Bang Rasmussen <sebra@itu.dk> github:Sebliend"
date: "GitHub repository: <https://github.com/ITU-BDSA2026-GROUP22/Bison>"

numbersections: true
papersize: a4
geometry: margin=2.5cm

header-includes:
  - \setkeys{Gin}{keepaspectratio}
  - \usepackage{etoolbox}
  - \usepackage{needspace}
  - \AtBeginEnvironment{longtable}{\Needspace{14\baselineskip}}
  - \apptocmd{\tableofcontents}{\clearpage}{}{}
  - \usepackage{float}
  - \usepackage{placeins}
  - \pretocmd{\subsection}{\FloatBarrier}{}{}
  - \AtBeginEnvironment{figure}{\ifnum\value{figure}=6 \setkeys{Gin}{trim=0 70 0 20,clip}\fi}
  - \AtBeginEnvironment{figure}{\ifnum\value{figure}=8 \setkeys{Gin}{trim=0 200 0 20,clip}\fi}
  - \AtBeginEnvironment{figure}{\ifnum\value{figure}<3 \floatplacement{figure}{H}\fi}

---
# Design and Architecture of _Bison_

## Domain model

![Domain model](images/Domain%20model.pdf){width=100% height=85%}

The domain model shows the main things Bison stores and how they are connected. An author writes Posts. Post is abstract, and Observation, Comment and Proposal are the three kinds of posts. A comment or a proposal belongs to one observation. An observation and a proposal both point to a Taxon, which is the species. A Taxon can have a parent taxon, for example a genus above a species. An observation can have one Picture, but it is optional.

The green classes come from ASP.NET Identity. IdentityUser is used for login. Our author is a separate class. When a user logs in we find or create the author with the same email so the two are linked by email and not by a foreign key. The role and claim tables are created by Identity but we do not use them but could be used for setting up admins/moderators on the website.

Achievements are not in the model. They are calculated from a user's observations, comments and pictures and are not saved in the database.

## Architecture — In the small

![Onion model](images/Package%20Diagram1.pdf){width=100% height=85%}

Bison is split into three projects that follow the onion architecture. 

Bison.Core is the innermost layer and depends on nothing. It has the domain models (Author, Post, Observation, Comment, Proposal, Picture, Taxon), the DTOs, and the repository interfaces (IAuthorRepository, IObservationRepository, ITaxonRepository).

Bison.Infrastructure is the middle layer and depends on Bison.Core. It has the database, the seeding code, and the repositories that implement the interfaces from Core with EF Core and SQLite. It also has TaxonFilterService and the taxon filter generated from Dafny.

Bison.Razor is the outermost layer and depends on both of the others. It has the Razor Pages, the achievements, the picture upload and the startup code in Program.cs, where the services are set up. Both test projects reference Bison.Razor.

All dependencies point inward. For example, the pages use the repository interfaces from Core, and the actual repositories from Infrastructure are plugged in at startup.

## Architecture of deployed application

![Deployed Application](images/DeployedApplication.pdf){width=85% height=85%}

Bison is a client-server application. The server is the Bison.Razor ASP.NET Core app. It runs on an Azure App Service called bdsagroup22bison. The server stores its data in a SQLite file, bison.db, which it reads and writes with EF Core.

The client is the user's web browser. It sends HTTPS requests to the server and gets HTML pages back. We do not have a separate frontend, because the pages are made on the server with Razor Pages.

Users can log in with GitHub. The browser is redirected to GitHub to sign in. After that, the server talks to GitHub with OAuth to get the user's identity. GitHub is only used for login.

The app is deployed to Azure by a GitHub Actions workflow when we push to the main branch.

## User activities

When users first visit Bison, they see the public timeline at `/`. It shows the 32 newest observations and a menu with **Public Observations**, **Register** and **Login**.

Figure \ref{fig:user-activities} shows what a user can do in Bison before and after logging in. The outer lanes show the user's actions, and the middle lane shows how Bison responds to them.

**Logged-out users** can read all public content but cannot post anything. They can browse the timeline and open an observation with its picture, comments and proposals (`/ob/{id}`). They can also open any user's observations (`/{Author}`) and achievements (`/{Author}/achievements`).

**Logged-in users** can do everything a logged-out user can. They can also open their own observations and achievements from the menu, and post an observation with a taxon and a text of up to 500 characters. A picture is optional, but it must be a JPEG or PNG of up to 2 MB and have a license. On an observation's page (`/ob/{id}`), they can comment or propose a taxon. Finally, they can open **About me** (`/AboutMe`), which shows the data we store about them.

Bison checks all input before saving it. If the input is invalid, nothing is saved and the form is shown again.

**Register and log in.** A user can register with an email and a password, log in with an existing account, or log in with GitHub. If the details are rejected, the page is shown again with an error message. If they are accepted, the user returns to the timeline, which now includes a form for posting observations. The menu changes to **My Observations**, **My Achievements**, **Public Observations**, **About me** and **Logout**.

**Forget me and log out.** The **Forget me** action is on the About me page. It deletes the account together with the user's comments and proposal history. The user chooses whether their observations are deleted too or kept without their name. Both **Forget me** and **Logout** end the session and return the user to the public timeline.

**Access control.** The forms are hidden from logged-out users, but access is also checked on the server. The About me page requires a login, and requests to post an observation, comment or proposal are rejected if the user is not logged in.

![Activity diagram of User activities](images/user_activities.pdf){#fig:user-activities width=100% height=85%}

## Sequence of functionality/calls through _Bison_

Figure \ref{fig:sequence} shows what happens when a logged-out user requests the root endpoint `/`.

Besides the browser and the SQLite database, the diagram shows these parts of the system:

- **ASP.NET Core** is the web framework. It runs the middleware set up in `Program.cs` and picks the page.
- **PublicModel** and **PictureModel** are part of `Bison.Razor`. They handle `/` and `/picture/{id}`.
- **RazorView** is part of the framework. It renders `Public.cshtml` inside `_Layout.cshtml`.
- **ObservationRepository** and **TaxonRepository** are part of `Bison.Infrastructure`. They implement the interfaces from `Bison.Core`.
- **BisonDbContext** is part of `Bison.Infrastructure`. It translates LINQ queries into SQL, and rows into objects.

Three kinds of messages are involved. The browser and the server communicate over HTTP. Inside the server, our classes call each other with C# methods. Finally, the repositories use EF Core (`BisonDbContext`), which sends SQL to SQLite.

The remaining repositories are not called in this scenario, since the user neither logs in nor posts anything.

**Request (steps 1–2).** ASP.NET Core receives `GET /`. The request has no login cookie, so the user is anonymous. Routing selects `PublicModel`, because `Public.cshtml` is declared with `@page "/"`. Its `OnGet` method is called with the default values `page = 1` and `taxon = null`.

**Observations (steps 3–8).** `PublicModel` calls `GetAllObservationsAsync` on the observation repository. EF Core translates the call into one SQL query, which joins the `Posts` table with authors and taxons. `OnGet` then sorts the observations in memory and keeps the 32 newest. As a result, every request loads all observations, which will slow the page down as the database grows.

**Taxons (steps 9–14).** `PublicModel` calls `GetTaxonsWithNamesAsync` on the taxon repository, which returns all taxons that have a Danish name, sorted by name. They fill the species list in the observation form. The form is only shown to logged-in users, so this query is unnecessary for a logged-out user.

**Rendering (steps 15–18).** `OnGet` returns a `PageResult`, and Razor renders the view (`Public.cshtml` inside `_Layout.cshtml`) to HTML, which is returned with status `200 OK`.

**Static files and pictures (steps 19–30).** The browser reads the HTML and requests the stylesheet and icons it refers to. These files are served by the `UseStaticFiles` middleware, which runs before routing, so the requests never reach a page model. Pictures are stored in the database, so for each observation with a picture, the browser also requests `/picture/{id}`. `PictureModel` loads the picture from the database through the observation repository with `FindAsync` and returns its bytes and content type. This loop runs once for each observation on the page that has a picture, after which the page is fully rendered.

In total, loading the page takes two SQL queries, plus one for each picture.

![Sequence diagram of Calls through Bison](images/sequence_diagram.png){#fig:sequence width=100% height=85%}

## Own Feature
In week 13 we added *achievements*. Users unlock badges based on their activity in Bison. We designed the feature so that a new achievement takes one class and one line of registration.
 
### What the user sees
 
Each profile has an achievements page at `/{author}/achievements`, which is reached through the author links on the timelines. The page groups achievements by type: *Scout* (posting observations), *Ornithologist* (proposals), *Chatterbox*, *Photographer* and *Explorer* (observing different taxa). Scout and Ornithologist have five tiers each: Novice (1), Apprentice (10), Journeyman (100), Expert (1,000) and Master (10,000). Only the tiers up to the first locked one are shown. The remaining tiers are hidden, so a new user is not bombarded with locked achievements.
 
### Design
 
Every achievement implements `IAchievement`. The interface defines metadata (`Group`, `Title`, `Description`, `IconPath`) and one method, `GetProgressAsync(AchievementContext)`, which returns current and required progress. `AchievementContext` gives the achievement the author's id, name and the observation repository.
 
`AchievementService` knows nothing about specific achievements. It gets all achievements through dependency injection, checks each one for the given user, and groups the results so each type (e.g. *Scout*) is shown together with its tiers. The grouping also decides which tiers are hidden.
 
The class diagram shows how the achievement classes relate to each other and to the repositories. The packages show which layer of our onion architecture each class belongs to: the achievement classes live in `Bison.Razor`, while the repository interfaces they depend on live in `Bison.Core`.

![Class diagram of the achievement feature](images/achievements_class_diagram.pdf){width=100% height=85%}

All achievements are registered in one place, `AchievementList.Register`:
 
```csharp
services.AddSingleton<IAchievement>(new ScoutAchievement("Novice", 1, PlaceholderIcon));
services.AddSingleton<IAchievement>(new ScoutAchievement("Apprentice", 10, PlaceholderIcon));
// ...
services.AddSingleton<IAchievement>(new ExplorerAchievement(5, PlaceholderIcon));
```
 
Adding a new tier is one line. Adding a new kind of achievement is one class implementing `IAchievement` plus one line. The service and the page never change, and at most a repository needs a new query.
 
Currently, all achievements use the same placeholder image as their icon, but replacing an achievement's icon is a two-step process: add an image file to `src/Bison.Razor/wwwroot/images/achievements/`, then use that file's path instead of `PlaceholderIcon` in `AchievementList.Register`.
 
### Interactions with other features
 
Achievements store nothing in the database. They are calculated from what users do elsewhere in Bison, so they touch almost every other feature:
 
| Feature              | Interaction with achievements                                                                     |
|----------------------|---------------------------------------------------------------------------------------------------|
| Posting observations | Counts towards *Scout*                                                                            |
| Taxonomy             | *Explorer* counts the number of different taxa a user has observed                                |
| Proposals            | Count towards *Ornithologist*                                                                     |
| Comments             | Unlock *Chatterbox*                                                                               |
| Picture upload       | Observations with a picture unlock *Photographer*                                                 |
| Timelines            | Each user timeline links to that user's achievements page                                         |
| Login and navigation | Logged-in users get a *My Achievements* link in the navigation bar                                |
| *Forget me*          | Deletes the user's data, so their achievements disappear with it, without any extra cleanup code |
 
### Development process and CI/CD
 
The first version queried `BisonDBContext` directly, because repositories did not exist yet. While the feature was in progress, PR #50 introduced repositories, so we merged `main` into the feature branch and rewrote the achievements to use them before merging PR #53. PR #54 moved the repositories and entities into `Bison.Core` and `Bison.Infrastructure` as part of our onion architecture, which changed namespaces across the code base. Since development on the feature branch had continued in parallel, the next merge (PR #56) required resolving the resulting conflicts.
 
The *Build and test* workflow ran on every push to every branch. It verified the Dafny code, built the solution and ran all unit, integration and end-to-end tests. This told us whether the code still passed all our tests after merges and conflict resolution. Every merge into `main` triggered our deployment workflow, which built and published the application and deployed it to Azure App Service.

# Process
## Build, test, release, and deployment

![GitHub Workflows UML Activity Diagram](images/GitHubWorkflowsUMLDiagram.pdf){width=100% height=85%}

The diagram shows our three GitHub Actions workflows.

Build and test (a): This workflow runs on every push and every pull request on every branch. It sets up .NET 8 and Dafny, then verifies the taxon filter with Dafny and then generates a C# translation of it. Then it restores, builds, and tests the whole solution. The test step runs our unit tests, integration tests, and our Playwright end-to-end tests. If any of the steps fail (e.g. the Dafny step, the build step, or the test step), the commit or pull request is then marked as failed on GitHub.

Deployment (b): This workflow runs on every push to the main branch, which in practice means whenever a pull request is merged. Its first job, titled “build” in the figure, builds the .NET solution in Release configuration, then it publishes the Bison.Razor project and uploads the result as an artifact. If the first job succeeds, it starts the second job “deploy”. It downloads the artifact, logs into Azure and deploys it to our Azure Web App. A push to the main branch starts workflows (a) and (b) in parallel, so deployment does not wait for the tests. The web application is available at: https://bdsa2026group22bison.azurewebsites.net/

Release (c): Only our retired CLI application (the one that can be found on the bison_cli branch) uses the release workflow. Pushing a tag starting with “v” builds the CLI, publishes single-file executables for Windows, Linux, and macOS, then zips them and creates a GitHub release. We have only made one release: v1.0. The workflow has a test step, but it targets the application project and so runs no tests. The web application has no separate release, so deploying the main branch is how a new version reaches users.

## Team work
Our project board right before hand-in:

![Project Board right before hand-in](images/ProjectBoard.png){#fig:project-board width=80%}

Figure \ref{fig:project-board} shows our project board right before hand-in. Only one issue is not in the "Done" column: Issue #9, titled "Week3 1.c) Enable automatic code formatting". Very late into development, we discovered that some group members had not enabled automatic code formatting. We forgot to check and to enforce a shared formatting configuration, so formatting ended up being left to each team member's own editor. Reformatting the codebase just before the deadline would be unwise, so we decided to instead mark the issue as "Not planned". 

The application has all the required features: Both public and private timelines with pagination, observation details, login with both ASP.NET Core Identity and GitHub, making observations where pictures are optional, comments, proposals, and the verified taxon filter.

The flow of activities from when we get a new task to a feature being merged into the main branch:

![UML Activity Diagram of flow from task to implemented feature](images/UML_Diagram_issue_to_merge.pdf){width=100% height=55%}

The diagram shows the flow of activities from a new task to a feature getting merged into the main branch.
Every week, the project description gave us new tasks. We did group meetings where we discussed each task, created an issue for the tasks, and then agreed on who would work on which tasks. GitHub Actions added the issue to our project board automatically. 

The group members who were assigned to the task created a feature branch from main and then developed in small commits. Every push would then start the “Build and test” workflow automatically through GitHub Actions. A failing build or test sent the group member back to development phase, where they would then repeat developing the feature till the build and tests succeeded.

While a task was in process, we held follow-up meetings, where group members reported progress and could ask for help, similar to a stand up meeting. 

When the feature was finished and the build and tests succeeded, the group member would open a pull request to the main branch. GitHub would then add it to the project board, label it based on which files it changed, and run “Build and test” again. Another group member would then review the pull request, and either ask for changes or merge the pull request. After the merge, main was built, tested, and deployed then the feature branch was then deleted and the issue was manually closed.

In practice, we did not always follow this activity flow. Sometimes, we outright forgot to create the initial issue of the task we started on. When reviewing pull requests, most of the reviews that happened during online meetings were not recorded as reviews on GitHub. The reviewer was supposed to merge, but the author ended up doing it often instead. Out of 40 merged pull requests, 20  were merged by the author. Some commits were too large. Our main branch had no protection rule that required a review or passing checks, so nothing enforced the flow. Adding such a rule to properly enforce the flow would be the first thing we would change.

## How to make _Bison_ work locally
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

## How to run test suite locally

You can run all the tests with a single command from the root of the repository. Our tests are split into two projects: one for unit and integration tests, and one for end-to-end tests that use a real browser. On top of that, one part of the code is proven correct with Dafny.
 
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
 
### What the tests cover
 
- **Unit** — `PictureTests`, `AchievementServiceTests` (xUnit). Checks that uploaded files are recognised as JPEG or PNG from their content, and that other files are rejected. Checks that achievements are grouped, locked, unlocked and hidden correctly, using a fake achievement with fixed progress, so the tests don't depend on a database.
- **Integration (database)** — `AchievementTests` (xUnit, EF Core, SQLite). Scout and Ornithologist thresholds against a real SQLite database, and that other authors' data is ignored.
- **Integration (HTTP)** — `TimelineApiTests`, `PaginationTests`, `PublicPageTests` (xUnit, `WebApplicationFactory`). Public and private timelines return HTML with the right observations. Pagination gives 32 per page, newest first, with no overlap and a correct *next* link. Posting creates an observation, and empty text does not.
- **End-to-end** — `EndToEndTests`, `ObservationTests` (Playwright, axe-core). Login and wrong passwords. The observation box appears only when logged in. Posting, the 500-character limit, empty input, refreshing without double-posting, and picture upload with thumbnails and error messages. Accessibility of the front page, logged in and out.
- **Formal verification** — `src/Bison.Dafny/TaxonFilter.dfy` (Dafny 4.11). Proves that filtering by taxon returns exactly the observations in that taxon or its sub-taxa, and nothing else. It is verified and re-translated to `TaxonFilter.cs` on every CI run. The generated file is committed, so running the tests locally does not require Dafny.

# Ethics

## License
Bison is released under the MIT License (see `LICENSE` in the repository root). We chose MIT because it is short, permissive and widely used: anyone may use, modify and redistribute the code, as long as the copyright notice is kept. It is also compatible with the libraries Bison depends on, such as ASP.NET Core and Entity Framework Core, which are themselves MIT-licensed.

The MIT License only covers our source code, not content that users upload. When users attach a picture to an observation, they must choose a Creative Commons license for it (CC BY 4.0, CC BY-SA 4.0, CC BY-ND 4.0, CC BY-NC 4.0, CC BY-NC-SA 4.0 or CC BY-NC-ND 4.0). The chosen license is stored with the picture and shown next to it, so other users know how they are allowed to reuse it.

## LLMs, ChatGPT, CoPilot, and others
Claude Opus, Claude Fable, and ChatGPT 5.6 Sol were used sparingly during the development of the project.
The exact model versions may vary a bit, as these AI models were updated by the various AI companies throughout the development of the project.

When LLMs were used, they were primarily used for:

- To deepen our understanding of the various programming concepts. E.g. we would try to explain the concepts we learned during lectures back to an LLM to test our own understanding.
- As a supplementary aid to StackOverflow / Googling / searching the documentation. E.g. if we get a code error but could not understand what was wrong from the output, then it would help us understand what the error meant. Important note: LLMs were not used as pure replacements for the other aids. We used LLMs to find the specific information we needed, and then try to go directly to the source if possible.
- Thinking of edge cases for automated tests
- Help us understand what was causing merge conflicts and how to resolve them

In a few instances, Claude was given access so that it could read the code base and helped us with specific tasks. Claude was added as a co-author on these commits:

- When we refactored the code base to fit the Onion Architecture, lots of old files were deleted. Claude was used to help double check that these files could be safely deleted (Commits: 329fbd5 and 48ebf87)
- When fixing the tests on the bison_cli branch, Claude was used to help understand and set up the "WebServiceFixture.cs" script, as well as diagnose the tests that needed to be changed (Commit: 914bc79)

Finally Claude was used to proofread the grammar and spelling for the report and it also pointed out some formatting errors such as missing whitespace.

LLMs impact on our development speed:
Using LLMs to deepen our own understanding was incredibly helpful. In addition, several of us have programming experience from before LLMs became as powerful as today, where we would often have to spend time searching online forums or scouring the documentation for things related to specific issues. LLMs severely reduce the amount of time spent on such tasks. We believe we used LLMs responsibly and consciously throughout the project, so we got most of the positives of using LLMs during development, while avoiding most of the negatives, such as "comprehension debt". Thus, we believe that LLMs overall had a positive impact on our development speed.
