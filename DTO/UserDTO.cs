using studentApi.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace studentApi.DTO
{
    public class UserDTO
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        [Compare(nameof(Password))]
        public string PasswordConf { get; set; }

        public List<int> RolesId { get; set; } 
    }
}
