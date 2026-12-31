using System.Text.RegularExpressions;
using LightStoreAspNet.Data;
using LightStoreAspNet.Models;
using LightStoreAspNet.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LightStoreAspNet.Pages;

public class AccountModel : PageModel
{
    private static readonly string[] Cities = { "Jeddah", "Riyadh", "Dammam", "Makkah", "Madinah", "Other" };

    private readonly AppDbContext _db;

    public AccountModel(AppDbContext db) => _db = db;

    public bool LoggedIn { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public string? UserPhone { get; set; }
    public string? UserCity { get; set; }
    public string FirstName => string.IsNullOrWhiteSpace(UserName) ? "" : UserName.Split(' ')[0];
    public int Visits { get; set; }
    public string SessionId { get; set; } = "";
    public bool IsAdmin { get; set; }
    public string? Notice { get; set; }
    public string Theme { get; set; } = "light";
    public string? LastVisitCookie { get; set; }
    public string? RememberedCookie { get; set; }
    public string? LastSignupCookie { get; set; }
    public List<CookieInfo> Cookies { get; set; } = new();
    public int UserCount { get; set; }
    public int ProductCount { get; set; }
    public int MessageCount { get; set; }
    public bool JustSignedUp { get; set; }

    // ---- Edit account details form ----
    [BindProperty] public string? ProfileName { get; set; }
    [BindProperty] public string? ProfileEmail { get; set; }
    [BindProperty] public string? ProfilePhone { get; set; }
    [BindProperty] public string? ProfileCity { get; set; }
    public string? ProfileSuccess { get; set; }
    public string? ProfileError { get; set; }
    public string ProfileMsgClass => ProfileError is not null
        ? "form-msg is-error"
        : (ProfileSuccess is not null ? "form-msg is-success" : "form-msg");
    public string? ProfileMessage => ProfileError ?? ProfileSuccess;

    // ---- Change password form ----
    [BindProperty] public string? CurrentPassword { get; set; }
    [BindProperty] public string? NewPassword { get; set; }
    [BindProperty] public string? ConfirmNewPassword { get; set; }
    public string? PasswordSuccess { get; set; }
    public string? PasswordError { get; set; }
    public string PasswordMsgClass => PasswordError is not null
        ? "form-msg is-error"
        : (PasswordSuccess is not null ? "form-msg is-success" : "form-msg");
    public string? PasswordMessage => PasswordError ?? PasswordSuccess;

    public record CookieInfo(string Name, string Value);

    public async Task OnGetAsync(int? welcome)
    {
        JustSignedUp = welcome == 1;
        Notice = TempData["AdminFlash"] as string;
        ProfileSuccess = TempData["ProfileOk"] as string;
        PasswordSuccess = TempData["PasswordOk"] as string;
        await LoadPageAsync();
    }

    /// <summary>Fills every property the page renders (session, cookies, counters, profile form).</summary>
    private async Task LoadPageAsync()
    {
        UserName = HttpContext.Session.GetString("UserName");
        UserEmail = HttpContext.Session.GetString("UserEmail");
        LoggedIn = UserName is not null;
        IsAdmin = HttpContext.Session.GetString("IsAdmin") == "1";
        Visits = HttpContext.Session.GetInt32("Visits") ?? 0;
        SessionId = HttpContext.Session.Id;

        Theme = Request.Cookies["light_theme"] ?? "light";
        LastVisitCookie = Request.Cookies["light_last_visit"];
        RememberedCookie = Request.Cookies["light_user"];
        LastSignupCookie = Request.Cookies["light_last_signup"];

        Cookies = Request.Cookies
            .Select(c => new CookieInfo(c.Key, c.Value))
            .OrderBy(c => c.Name)
            .ToList();

        // Remember when this browser last opened the account page.
        var stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Response.Cookies.Append("light_last_visit", stamp, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            SameSite = SameSiteMode.Lax
        });

        UserCount = await _db.Users.CountAsync();
        ProductCount = await _db.Products.CountAsync();
        MessageCount = await _db.Messages.CountAsync();

        if (LoggedIn)
        {
            var user = await CurrentUserAsync();
            if (user is not null)
            {
                UserPhone = user.Phone;
                UserCity = user.City;
                // On GET these are empty → show the database values.
                // After a failed POST this is null-coalesced, so the typed values stay.
                ProfileName ??= user.FullName;
                ProfileEmail ??= user.Email;
                ProfilePhone ??= user.Phone;
                ProfileCity ??= user.City;
            }
        }
    }

    private async Task<UserAccount?> CurrentUserAsync()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id is not null)
        {
            var byId = await _db.Users.FindAsync(id.Value);
            if (byId is not null) return byId;
        }

        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email)) return null;
        return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public IActionResult OnPostTheme(string theme)
    {
        theme = theme == "dark" ? "dark" : "light";
        Response.Cookies.Append("light_theme", theme, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = false,
            SameSite = SameSiteMode.Lax
        });
        return RedirectToPage("/Account");
    }

    // ---- Edit account details (UPDATE the Users row) ----
    public async Task<IActionResult> OnPostProfileAsync()
    {
        var user = await CurrentUserAsync();
        if (user is null) return Redirect("/login.html");

        var name = (ProfileName ?? "").Trim();
        var email = (ProfileEmail ?? "").Trim().ToLowerInvariant();
        var phone = (ProfilePhone ?? "").Trim();
        var city = (ProfileCity ?? "").Trim();

        var errors = new List<string>();
        if (name.Replace(" ", "").Length < 3)
            errors.Add("Please enter your full name (at least 3 letters).");
        if (!Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$"))
            errors.Add("Please enter a valid email address, e.g. name@example.com.");
        if (!Regex.IsMatch(phone.Replace(" ", "").Replace("-", ""), @"^(?:\+9665|05)\d{8}$"))
            errors.Add("Please enter a Saudi mobile number, e.g. 05XXXXXXXX.");
        if (!Cities.Contains(city, StringComparer.OrdinalIgnoreCase))
            errors.Add("Please choose the city we should deliver to.");
        // The admin account is identified by its email in DbSeeder.AdminEmail; changing it would
        // stop it from being the admin on the next start, so the email is locked for that account.
        if (user.IsAdmin && !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            errors.Add("The admin email is fixed — it is what identifies the admin account. You can still change the name, phone and city.");
        if (errors.Count == 0
            && !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)
            && await _db.Users.AnyAsync(u => u.Id != user.Id && u.Email.ToLower() == email))
            errors.Add("An account with this email already exists.");

        if (errors.Count > 0)
        {
            ProfileError = string.Join(" ", errors);
            ProfileName = name;
            ProfileEmail = email;
            ProfilePhone = phone;
            ProfileCity = city;
            await LoadPageAsync();
            return Page();
        }

        // ---- UPDATE the row in the Users table ----
        user.FullName = name;
        user.Email = email;
        user.Phone = phone;
        user.City = Cities.First(c => string.Equals(c, city, StringComparison.OrdinalIgnoreCase));
        await _db.SaveChangesAsync();

        // Keep the session (and the remember-me cookie, if present) in sync.
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserEmail", user.Email);
        if (!string.IsNullOrEmpty(Request.Cookies["light_user"]))
        {
            Response.Cookies.Append("light_user", user.Email, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            });
        }

        TempData["ProfileOk"] = "Account details saved to the Users table.";
        return RedirectToPage("/Account");
    }

    // ---- Change password (re-hash the password in the Users row) ----
    public async Task<IActionResult> OnPostPasswordAsync()
    {
        var user = await CurrentUserAsync();
        if (user is null) return Redirect("/login.html");

        var current = CurrentPassword ?? "";
        var next = NewPassword ?? "";
        var confirm = ConfirmNewPassword ?? "";

        var errors = new List<string>();
        if (!PasswordHasher.Verify(current, user.PasswordHash))
            errors.Add("Your current password is incorrect.");
        if (next.Length < 8 || !next.Any(char.IsLetter) || !next.Any(char.IsDigit))
            errors.Add("Use at least 8 characters with one letter and one number.");
        if (next != confirm)
            errors.Add("The two passwords do not match.");

        if (errors.Count > 0)
        {
            PasswordError = string.Join(" ", errors);
            await LoadPageAsync();
            return Page();
        }

        user.PasswordHash = PasswordHasher.Hash(next);
        await _db.SaveChangesAsync();

        TempData["PasswordOk"] = "Password updated. Use the new password the next time you log in.";
        return RedirectToPage("/Account");
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete("light_user");
        return RedirectToPage("/Account");
    }
}
