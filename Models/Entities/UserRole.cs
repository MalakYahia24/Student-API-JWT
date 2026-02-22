using Microsoft.EntityFrameworkCore;

namespace studentApi.Models.Entities
{
    [PrimaryKey(nameof(UserId),nameof(RoleId))]

    public class UserRole
    {
        public int UserId { get; set; }

        public SysUser User { get; set; }

        public int RoleId { get; set; }

        public Role Role { get; set; }
    }
}
