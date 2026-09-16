using Microsoft.AspNetCore.Identity;

namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}