using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace IdentityApi.Entities
{
    public class CustomUser : IdentityUser
    {
        [StringLength(100)]//data annotation
        public string FirstName { get; set; } = default!;
        [StringLength(100)]
        public string LastName { get; set; } = default!;
        public ICollection<UserAplication> UserAplications { get; set; }
        public int IdSede { get; set; }
        public int IdPerson { get; set; }
        public Sede Sede { get; set; }
        public Person Person { get; set; }
    }
}
