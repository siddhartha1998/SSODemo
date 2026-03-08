using Microsoft.AspNetCore.Identity;

namespace SingleSignOn.Api.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
