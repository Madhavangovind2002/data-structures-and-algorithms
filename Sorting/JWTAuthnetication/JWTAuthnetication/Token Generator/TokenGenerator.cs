using JWTAuthentication.Dal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWTAuthentication
{
    public class TokenGenerator : ITokenGenerator
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<TokenGenerator> _logger;
        private readonly UserDal _userDal;

        public TokenGenerator(IConfiguration configuration, ILogger<TokenGenerator> logger, UserDal userDal)
        {
            _configuration = configuration;
            _logger = logger;
            _userDal = userDal;
        }
        public string CreateJWTToken(string userName, string role)
        {
            var claim = new Claim[]
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, role)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
            var securityCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _configuration["JWT:Issuer"], 
                _configuration["JWT:Audience"], 
                claim, 
                expires: DateTime.Now.AddMinutes(15), 
                signingCredentials: securityCredentials);
            
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
