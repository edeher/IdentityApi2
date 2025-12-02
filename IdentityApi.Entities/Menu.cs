namespace IdentityApi.Entities
{
    public class Menu : EntityBase
    {
        //public int IdMenu { get; set; }
        public string DisplayName { get; set; } = default!;
        public int IdAplication { get; set; }
        public Aplication Aplication { get; set; }
        public ICollection<MenuRole> MenuRoles { get; set; }
        public int? ParentMenuId { get; set; }

        public Menu ParentMenu { get; set; }

        // Colección de menús hijos
        public ICollection<Menu> Children { get; set; }
    }
}
