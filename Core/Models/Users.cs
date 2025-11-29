using Microsoft.AspNetCore.Identity;

namespace Lab1.Core.Models
{
    public class Users : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
    }
}
