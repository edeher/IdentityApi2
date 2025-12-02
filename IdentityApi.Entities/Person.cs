namespace IdentityApi.Entities
{
    public class Person : EntityBase
    {
        //public int IdPerson { get; set; }
        public string Name { get; set; }
        public ICollection<CustomUser> Users { get; set; }
    }
}
