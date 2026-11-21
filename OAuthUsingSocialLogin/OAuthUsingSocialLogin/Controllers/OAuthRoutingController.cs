using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace OAuthUsingSocialLogin.Controllers
{
    [ApiController]
    [Route("login")]
    public class OAuthRoutingController : Controller
    {

        [HttpGet]
        [Route("Google")]
        public async Task RouteToGoogle()
        {
            await HttpContext.ChallengeAsync("Google", new AuthenticationProperties { RedirectUri = "/" });
        }

        [HttpGet]
        [Route("Microsoft")]
        public async Task RouteToMicrosoft()
        {
            await HttpContext.ChallengeAsync("Microsoft", new AuthenticationProperties { RedirectUri = "/" });
        }

        [HttpGet]
        [Route("Facebook")]

        public async Task RouteToFacebook()
        {
            await HttpContext.ChallengeAsync("Facebook", new AuthenticationProperties { RedirectUri = "/" });
        }
    }
}
