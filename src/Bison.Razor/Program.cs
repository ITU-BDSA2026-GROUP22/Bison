using Bison.Razor.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimpleDB;
using Bison.Razor;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Public", "obs");
    options.Conventions.AddPageRoute("/Public", "ob");
    options.Conventions.AddPageRoute("/UserTimeline", "obs/{author}");
});
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IObservationService, ObservationService>();
builder.Services.AddScoped<ITaxonFilterService, TaxonFilterService>();

builder.Services.AddScoped<IObservationRepository, ObservationRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<ITaxonRepository, TaxonRepository>();

string dataFolder = Path.GetFullPath(
    Path.Combine(builder.Environment.ContentRootPath, "../Bison.CSVDBService")
);

builder.Services.AddSingleton<IDatabaseRepository<Comment>>(
    new CSVDatabase<Comment>(Path.Combine(dataFolder, "comments.csv"))
);

builder.Services.AddSingleton<IDatabaseRepository<Proposal>>(
    new CSVDatabase<Proposal>(Path.Combine(dataFolder, "proposals.csv"))
);

string databasePath = Path.Combine(builder.Environment.ContentRootPath, "bison.db");
string? databasePathFromSettings = builder.Configuration["BisonDatabasePath"];
if (databasePathFromSettings != null)
{
    databasePath = databasePathFromSettings;
}
string connectionString = "Data Source=" + databasePath;

builder.Services.AddDbContext<BisonDBContext>(options =>
{
    options.UseSqlite(connectionString);
});

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<BisonDBContext>();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnSigningIn = async context =>
    {
        UserManager<IdentityUser> userManager =context.HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();

        IAuthorRepository authorRepository = context.HttpContext.RequestServices.GetRequiredService<IAuthorRepository>();

        if (context.Principal == null)
        {
            return;
        }

        IdentityUser? user = await userManager.GetUserAsync(context.Principal);

        if (user?.Email == null)
        {
            return;
        }

        Bison.Razor.Models.Author? existingAuthor = await authorRepository.GetAuthorByEmailAsync(user.Email);

        if (existingAuthor == null)
        {
            Bison.Razor.Models.Author author = new Bison.Razor.Models.Author
            {
                Name = user.UserName ?? user.Email,
                Email = user.Email
            };

            await authorRepository.AddAuthorAsync(author);
        }
    };
});


// wrapped in this if statement so this doesn't run during the github actions test
// (because github cant see login secrets, so this would always cause the github action
// thing to fail)
if (builder.Configuration["authentication:github:clientId"] != null) {
    builder.Services.AddAuthentication().AddGitHub(options => {
        options.ClientId = builder.Configuration["authentication:github:clientId"] ?? "";
        options.ClientSecret = builder.Configuration["authentication:github:clientSecret"] ?? "";
        options.CallbackPath = "/signin-github";
        options.Scope.Add("user:email");
    });
}


var app = builder.Build();

// Create the database if it does not exist, and seed it with the example data.
using (IServiceScope scope = app.Services.CreateScope())
{
    BisonDBContext context = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
    context.Database.EnsureCreated();
    DbInitializer.SeedDatabase(context);

    UserManager<IdentityUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    await IdentitySeeder.SeedUsersAsync(userManager);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

// Makes Program visible to the test project, so tests can start the app with WebApplicationFactory
public partial class Program { }
