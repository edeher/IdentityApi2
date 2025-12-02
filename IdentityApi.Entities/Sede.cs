namespace IdentityApi.Entities
{
    public class Sede : EntityBase
    {
        //public int IdSede { get; set; }
        public string Description { get; set; } = default!;
        public ICollection<CustomUser> Users { get; set; } = default!;
        public ICollection<SedeAplication> SedeAplications { get; set; }
    }
}
