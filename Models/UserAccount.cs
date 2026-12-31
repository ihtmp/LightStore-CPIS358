namespace LightStoreAspNet.Models;

/// <summary>A registered visitor (SQLite table "Users").</summary>
public class UserAccount
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? City { get; set; }
    public string PasswordHash { get; set; } = "";
    /// <summary>Only the single admin account can open /admin/products and write to the catalogue.</summary>
    public bool IsAdmin { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
