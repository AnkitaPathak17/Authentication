using Microsoft.AspNetCore.Identity;

namespace AuthApi.data
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        
    }
}
