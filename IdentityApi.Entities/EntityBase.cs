namespace IdentityApi.Entities
{
    public class EntityBase
    {        
        public int Id { get; set; }
        public bool Status { get; set; } = true;//soft delete
    }
}
