namespace IdentityApi.Entities
{
    public class MenuRole
    {
        public int IdMenu { get; set; }
        public string IdRole { get; set; }
        public Menu Menu { get; set; }
        public CustomRole Role { get; set; }
    }
}
