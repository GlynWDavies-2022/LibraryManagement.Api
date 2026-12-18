using Microsoft.AspNetCore.Identity;

namespace LibraryManagement.Api.Entities;

// We can't merge ApplicationUser with Member because ApplicationUser is owned
// by Identity Framework. Member is owned by us.

public class ApplicationUser : IdentityUser
{
}
