using studentApi.DTO;
using studentApi.Managers;
using studentApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;


namespace studentApi.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private AccountManager AccountManager;

        public AccountController(AccountManager AccountManager)
        {
            this.AccountManager = AccountManager;
        }

        [HttpPost("AddUser")]
        public IActionResult AddUser([FromBody]UserDTO user)
        {
            AccountManager.Register(user);
            return Created();
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDTO user) {
            var token = AccountManager.Authauntication(user);
            if (token == null) { return Unauthorized(); }
            return Ok(token);
        }


    }
}
