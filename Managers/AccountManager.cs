using studentApi.DTO;
using studentApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using studentApi.Models;

namespace studentApi.Managers
{
    public class AccountManager
    {
        private StudentDBConnect DBContext;
        private readonly IConfiguration _Configuration;
        public AccountManager(StudentDBConnect myDBContext , IConfiguration conf)
        {
            DBContext = myDBContext;
            _Configuration = conf;
        }

        public void Register(UserDTO user)
        {
            var newUser = new SysUser() { Password = user.Password ,
                                          UserName = user.UserName};
            newUser.UserRoles = user.RolesId.Select(x => new UserRole() { RoleId = x, User = newUser }).ToList();
            DBContext.Users.Add(newUser);
            DBContext.SaveChanges();
        }

        public string? Authauntication(LoginDTO loginDTO)
        {
            var user = DBContext.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role)
                .Where(x => x.UserName == loginDTO.UserName && x.Password == loginDTO.Password).FirstOrDefault();
            if(user==null) return null;

            List<Claim> myClaims = user.UserRoles.Select(x=> new Claim( ClaimTypes.Role,x.Role.Name)).ToList();
            string sk = _Configuration["JWT:SK"];

            var mySK = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(sk));
            var mySign = new SigningCredentials(mySK, SecurityAlgorithms.HmacSha256); 

            JwtSecurityToken myToken = new JwtSecurityToken(
                expires: DateTime.Now.AddHours(1),
                claims : myClaims,
                signingCredentials : mySign
            );
          return new JwtSecurityTokenHandler().WriteToken(myToken);    
            
        }

    }
}
