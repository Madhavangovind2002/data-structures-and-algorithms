using JWTAuthentication.Dal;
using JWTAuthentication.DTOModels;
using JWTAuthnetication.Model;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Refit;
using AutoMapper;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;
namespace JWTAuthnetication.Controllers
{
    [Route("api/[controller]")]
    public class RegisterUserAuthController : Controller
    {

        private readonly ILogger<RegisterUserAuthController> _logger;
        private readonly UserDal _userDal;
        private readonly IMapper _mapper;
        public RegisterUserAuthController(ILogger<RegisterUserAuthController> logger, UserDal userDal, IMapper mapper)
        {
            _logger = logger;
            _userDal = userDal;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("register")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IApiResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(IApiResponse))]
        public IActionResult RegisterNewUser(RegisterUserDto registerInputs)
        {
            if(registerInputs == null)
            {
                return BadRequest("Empty Username and Password");
            }
            var user = _mapper.Map<User>(registerInputs);
            _userDal.AddUser(user);
            return Ok("User Registered Sucessfully");
        }

        [HttpPost]
        [Route("Delete")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IApiResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(IApiResponse))]
        public IActionResult DeleteUser(string Email)
        {
            if (Email is null)
            {
                return BadRequest("Empty Email");
            }
            var result = _userDal.DeleteUser(Email);
            if (result)
            {
                return Ok("User Deleted SucessFully");
            }
            else
            {
                return BadRequest("User Not Found");
            }
        }
    }
}
