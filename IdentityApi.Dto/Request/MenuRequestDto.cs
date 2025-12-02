using IdentityApi.Entities;

namespace IdentityApi.Dto.Request
{
    public class MenuRequestDto
    {
        public string DisplayName { get; set; } = default!;
        public int IdAplication { get; set; }
        public List<string> IdRoles { get; set; } = default!;
        public int? ParentMenuId { get; set; }
    }
}
