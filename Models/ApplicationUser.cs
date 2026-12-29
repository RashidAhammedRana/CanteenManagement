using Microsoft.AspNetCore.Identity;

namespace CMS.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Company { get; set; }
    }
}