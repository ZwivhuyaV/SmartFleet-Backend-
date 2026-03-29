using Microsoft.AspNetCore.Identity;

namespace SmartFleet.Domain;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Viewer";
}