using JWTAuthentication.Dal;
using JWTAuthentication.DTOModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace JWTAuthentication.Controllers
{
    [Route("api/[Controller]")]
    public class LoginController: Controller
    {
        private readonly UserDal _userDal;
        private readonly ILogger<LoginController> _logger;
        private readonly ITokenGenerator _tokenGenerator;
        public LoginController(UserDal userDal, ILogger<LoginController> logger, ITokenGenerator tokenGenerator) 
        {
            _userDal = userDal;
            _logger = logger;
            _tokenGenerator = tokenGenerator;
        }
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(LoginInputDto loginInput)
        {
            if(string.IsNullOrEmpty(loginInput.UserName) || string.IsNullOrEmpty(loginInput.Password))
            {
                return BadRequest("Enter Valid Username and Password");
            }
            var user = _userDal.GetByUserName(loginInput.UserName);
            if (user != null)
            {
                if (_userDal.CheckPassword(loginInput.Password, user.Email))
                {
                    string token = _tokenGenerator.CreateJWTToken(user.Name, user.Role);
                    string Message = "Login Successful";
                    return Ok(new TokenResult { Token = token, Message = Message });
                }
            }
            return BadRequest("Invalid Username or Password");
        }
    }
}
