using LightStoreAspNet.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// When hosted (Render, Azure, Docker...) the platform provides the port in PORT.
// Locally the app uses http://*:8130 from appsettings.json: it listens on every network adapter
// (IPv4 and IPv6), so http://localhost:8130 works on this PC and http://<LAN-IP>:8130 works on a
// phone connected to the same Wi-Fi.
var hostedPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(hostedPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{hostedPort}");
}

builder.Services.AddRazorPages(options =>
{
    // Home.cshtml answers on "/index.html" and also on the bare root "/".
    options.Conventions.AddPageRoute("/Home", "");
});

// The SQLite file always lives next to the project (ContentRootPath), no matter which folder
// the app was started from. Without this, running "dotnet run --project D:\Ai\LightStore-CPIS358"
// from another directory would silently create a brand-new empty database there, so every
// account created earlier (customers, edited details, new passwords) would look "lost".
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=lightstore.db";
var sqliteBuilder = new SqliteConnectionStringBuilder(connectionString);
if (string.IsNullOrWhiteSpace(sqliteBuilder.DataSource))
{
    sqliteBuilder.DataSource = "lightstore.db";
}
if (!Path.IsPathRooted(sqliteBuilder.DataSource))
{
    sqliteBuilder.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqliteBuilder.DataSource);
}
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(sqliteBuilder.ToString()));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".LightStore.Session";
});

var app = builder.Build();

// Create the SQLite file and seed the demo catalogue / demo user on first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.UpgradeSchema(db);
    DbSeeder.Seed(db);
    DbSeeder.EnsureAdmin(db);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// HTML pages depend on who is signed in, so browsers must never reuse a cached copy
// (the back button, a phone tab restored later, etc. would otherwise show "Log in" again).
app.Use(async (ctx, next) =>
{
    ctx.Response.OnStarting(() =>
    {
        var type = ctx.Response.ContentType ?? "";
        if (type.StartsWith("text/html", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
            ctx.Response.Headers["Pragma"] = "no-cache";
            ctx.Response.Headers["Expires"] = "0";
        }
        return Task.CompletedTask;
    });
    await next();
});

// Cookie based "keep me signed in": rebuild the session from the light_user cookie.
app.Use(async (ctx, next) =>
{
    if (ctx.Session.GetString("UserEmail") is null)
    {
        var remembered = ctx.Request.Cookies["light_user"];
        if (!string.IsNullOrEmpty(remembered))
        {
            var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
            var user = db.Users.FirstOrDefault(u => u.Email == remembered);
            if (user is not null)
            {
                ctx.Session.SetInt32("UserId", user.Id);
                ctx.Session.SetString("UserName", user.FullName);
                ctx.Session.SetString("UserEmail", user.Email);
                ctx.Session.SetString("IsAdmin", user.IsAdmin ? "1" : "0");
            }
        }
    }
    await next();
});

app.MapRazorPages();

// Small JSON endpoint used by js/main.js to show the session status badge on every page.
// (Every page is a Razor Page, so the header itself is already rendered by the server.)
app.MapGet("/api/status", (HttpContext ctx) =>
{
    var visits = (ctx.Session.GetInt32("Visits") ?? 0) + 1;
    ctx.Session.SetInt32("Visits", visits);

    var name = ctx.Session.GetString("UserName");
    return Results.Json(new
    {
        loggedIn = name is not null,
        name,
        email = ctx.Session.GetString("UserEmail"),
        isAdmin = ctx.Session.GetString("IsAdmin") == "1",
        visits,
        theme = ctx.Request.Cookies["light_theme"] ?? "light",
        sessionId = ctx.Session.Id
    });
});

app.Run();
