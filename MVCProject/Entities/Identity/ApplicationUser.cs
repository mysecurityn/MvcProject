using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Server.HttpSys;

namespace MVCProject.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;
    }
}
