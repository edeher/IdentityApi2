namespace IdentityApi.Entities
{
    public class Aplication : EntityBase
    {
        //public int IdAplication { get; set; }
        public string Description { get; set; } = default!;        
        public ICollection<Menu> Menus { get; set; } = default!;
        public ICollection<SedeAplication> SedeAplications { get; set; }
        public ICollection<UserAplication> UserAplications { get; set; }
    }
}
