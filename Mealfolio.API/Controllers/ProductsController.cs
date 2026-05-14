using Mealfolio.API.BusinessLogic;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mealfolio.API.Controllers
{
	[Authorize]
	[Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductBL _productBL;

        public ProductsController(IProductBL productBL)
        {
            _productBL = productBL;
        }

        [HttpGet("{name}")]
        public IActionResult GetProductByName(string name)
        {
            try
            {
                ProductDTO productDTO = _productBL.GetProductByName(name);

                return Ok(productDTO);
            }
            catch (ArgumentException ex) { return BadRequest("Ugyldigt produktnavn..."); }
            catch (Exception ex) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
        }
    }
}
