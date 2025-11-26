using Microsoft.AspNetCore.Identity;

namespace Carbon.API.Domain.Entities;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}