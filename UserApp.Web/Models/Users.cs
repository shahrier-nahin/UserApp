using Microsoft.AspNetCore.Identity;

namespace UserApp.Web.Models;

public class Users : IdentityUser
{
    public string Status { get; set; } = "Unverified";

    public string? PreviousStatus { get; set; }

    public DateTime? LastLoginTime { get; set; }
}
