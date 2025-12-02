namespace IdentityApi.Entities
{
    public class UserAplication
    {
        public string IdUser { get; set; }
        public int IdAplication { get; set; }
        public CustomUser User { get; set; }
        public Aplication Aplication { get; set; }
    }
}
