using Microsoft.AspNetCore.Identity;

namespace IdentityApi.Entities
{
    public class CustomRole : IdentityRole
    {
        public bool CanCreate { get; set; }
        public bool CanDelete { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanSearch { get; set; } = true;
        public ICollection<MenuRole> MenuRoles { get; set; }
    }
}
