using LightStoreAspNet.Data;
using LightStoreAspNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LightStoreAspNet.Pages;

public class AboutModel : PageModel
{
    private readonly AppDbContext _db;

    public AboutModel(AppDbContext db) => _db = db;

    [BindProperty] public string? Name { get; set; }
    [BindProperty] public string? Email { get; set; }
    [BindProperty(Name = "message")] public string? ContactBody { get; set; }

    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }
    public string MsgClass => SuccessMessage is not null
        ? "form-msg is-success"
        : (ErrorMessage is not null ? "form-msg is-error" : "form-msg");

    // Header state: signed-in users see "Hi, name" + Log out instead of Log in / Sign up.
    public string? UserName { get; private set; }
    public bool LoggedIn => UserName is not null;
    public bool IsAdmin { get; private set; }
    public string FirstName => string.IsNullOrWhiteSpace(UserName) ? "" : UserName.Split(' ')[0];

    private void LoadHeader()
    {
        UserName = HttpContext.Session.GetString("UserName");
        IsAdmin = HttpContext.Session.GetString("IsAdmin") == "1";
    }

    public void OnGet()
    {
        LoadHeader();
        SuccessMessage = TempData["ContactOk"] as string;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        LoadHeader();
        var name = (Name ?? "").Trim();
        var email = (Email ?? "").Trim();
        var body = (ContactBody ?? "").Trim();

        if (name.Length < 3 || !email.Contains('@') || body.Length < 10)
        {
            ErrorMessage = "Please complete every field: your name, a valid email and a message of at least 10 characters.";
            return Page();
        }

        // ---- INSERT the contact message into the database ----
        _db.Messages.Add(new ContactMessage { Name = name, Email = email, Body = body });
        await _db.SaveChangesAsync();

        var first = name.Split(' ')[0];
        TempData["ContactOk"] = $"Thanks {first}! Your message was saved on the server. Our team replies within one business day.";
        return Redirect("/about.html#contact");
    }
}
