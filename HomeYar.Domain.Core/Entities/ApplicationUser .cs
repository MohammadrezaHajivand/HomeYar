
using Microsoft.AspNetCore.Identity;

namespace HomeYar.Domain.Core.Entities;

public class ApplicationUser : IdentityUser<int>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public Customer? Customer { get; set; }
    public Expert? Expert { get; set; }
}
