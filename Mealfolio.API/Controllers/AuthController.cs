using Mealfolio.API.BusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace Mealfolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
		private readonly IConfiguration _config;
		private readonly JWTFactory _jwtFactory;

		public AuthController(IConfiguration config)
        {
			_config = config;
			_jwtFactory = new JWTFactory(config);
		}

        [HttpPost("token")]
        public IActionResult GetToken([FromBody] string password)
        {
            if (password != _config["APISettings:Secret"])
                return Unauthorized(); // returns a 401 response
            string jwt = _jwtFactory.GenerateToken();
           
            return Ok(jwt);
        }
    }
}
