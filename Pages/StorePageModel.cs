using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LightStoreAspNet.Pages;

/// <summary>
/// Shared base for the store-front pages (Home, Shop, Login, Sign up) so the header can be
/// rendered by the server: guests get "Log in / Sign up", signed-in users get
/// "Hi, first name" + "Log out" and no longer see the guest buttons at all.
/// </summary>
public abstract class StorePageModel : PageModel
{
    public string? UserName { get; private set; }
    public bool LoggedIn => UserName is not null;
    public bool IsAdmin { get; private set; }
    public string FirstName => string.IsNullOrWhiteSpace(UserName) ? "" : UserName.Split(' ')[0];

    protected void LoadHeader()
    {
        UserName = HttpContext.Session.GetString("UserName");
        IsAdmin = HttpContext.Session.GetString("IsAdmin") == "1";
    }
}

public class HomeModel : StorePageModel
{
    public void OnGet() => LoadHeader();
}

public class ShopModel : StorePageModel
{
    public void OnGet() => LoadHeader();
}
