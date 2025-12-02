namespace IdentityApi.Entities
{
    public class SedeAplication
    {
        public int IdSede { get; set; }
        public int IdAplication { get; set; }
        public bool Status { get; set; }
        public Aplication Aplication { get; set; }
        public Sede Sede { get; set; }
    }
}
