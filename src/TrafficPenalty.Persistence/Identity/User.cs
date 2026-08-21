using Microsoft.AspNetCore.Identity;

namespace TrafficPenalty.Persistence.Identity;

public class User : IdentityUser
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
