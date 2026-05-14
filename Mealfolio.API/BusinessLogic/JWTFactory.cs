using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Mealfolio.API.BusinessLogic
{
    public class JWTFactory
    {
        private readonly IConfiguration _config;

        public JWTFactory(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken()
        {
            string secret = _config["JWTSettings:Secret"];
            double expiryMinutes = double.Parse(_config["JWTSettings:ExpiryMinutes"]);

			SymmetricSecurityKey key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secret));

			SigningCredentials creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

			JwtSecurityToken token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
