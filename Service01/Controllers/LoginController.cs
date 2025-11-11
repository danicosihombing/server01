using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Service01.InterfaceLogin;
using Service01.ViewModels;

namespace Service01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILogin _login;

        public LoginController(ILogin login)
        {
            _login = login;
        }

        [HttpPost("login")]
        public LoginAuthVM<AccountVM> Login([FromBody] LoginRequestVM req)
        {
            try
            {
                var a = _login.loginAuth(req.username, req.password);
                return a;
            }
            catch (Exception ex) 
            {
                return new LoginAuthVM<AccountVM>();
            }

        }


    }
}
