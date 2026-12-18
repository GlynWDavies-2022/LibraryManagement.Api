namespace LibraryManagement.Api.Entities;

// A Member is an ApplicationUser but an ApplicationUser is not necessarily a Member

// Since we have enabled Identity, when we create a new Member we need to create 
// a corresponding ApplicationUser account

public class Member
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public bool IsActive { get; set; }
    public ICollection<Loan> Loans { get; set; } = [];

    // Links this member to an ApplicationUser

    public required string UserId { get; set; } 

    // There is no navigation property. ApplicationUser is a security entity on a different level
}
