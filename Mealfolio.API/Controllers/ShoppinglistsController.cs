using Mealfolio.API.BusinessLogic;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Mealfolio.API.Controllers
{
	[Authorize]
	[Route("api/[controller]")]
	[ApiController]
	public class ShoppingListsController : ControllerBase
	{
        private readonly IShoppingListBL _shoppingListBL;
		private readonly IOrderlineBL _orderlineBL;

        public ShoppingListsController(IShoppingListBL shoppingListBL, IOrderlineBL orderlineBL)
		{
			_shoppingListBL = shoppingListBL;
			_orderlineBL = orderlineBL;
		}
		

		[HttpPost]
		public IActionResult CreateShoppingList([FromBody] ShoppingListDTO shoppingListDTO)
		{
			try
			{
				_shoppingListBL.CreateShoppingList(shoppingListDTO);
                return Ok();
			}
			catch (ArgumentException ex) { return BadRequest("Navnet eller id'et er ugyldigt..."); }
			catch (Exception ex) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
		}

		/*Orderlines*/
        [HttpPost("{shoppingListId}/orderlines")]
		public IActionResult PostOrderlineToShoppingList(int shoppingListId, [FromBody] OrderlineDTO orderlineDTO)
		{
			try
			{
				_orderlineBL.AddOrderlineToShoppingList(shoppingListId, orderlineDTO);
				return Ok();
			}
			catch (ArgumentException ex) { return BadRequest("Ugyldigt produkt eller antal..."); }
			catch (Exception ex) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
		}

		[HttpDelete("orderlines/{orderlineId}")]
		public IActionResult DeleteOrderlineFromShoppingList(int orderlineId)
		{
			try
			{
				_orderlineBL.DeleteOrderlineFromShoppingList(orderlineId);
                return Ok();
			}
			catch (ArgumentException ex) { return BadRequest("Ugyldigt orderline-id..."); }
            catch (Exception ex) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
        }

		/*Invitations*/
        [HttpPost("{shoppingListId}/invitations")]
        public IActionResult PostShoppingListInvitation(int shoppingListId, [FromBody] string userMail)
        {
            try
            {
                _shoppingListBL.CreateShoppingListInvitation(shoppingListId, userMail);
                return Ok();
            }
            catch (ArgumentException ex) { return NotFound(ex.Message); }
            catch (Exception ex) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
        }

		[HttpPost("invitations/accept")]
		public IActionResult AcceptShoppingListInvitation([FromBody] Invitation invitation)
		{
			try
			{
				_shoppingListBL.AcceptShoppingListInvitation(invitation);
				return Ok();
			}
			catch (ArgumentException ex) { return NotFound(ex.Message); }
			catch (Exception ex){return StatusCode(500, "Der opstod en uventet fejl på serveren...");}
		}

        [HttpGet("invitations/{userId}")]
        public async Task<IActionResult> GetInvitations(int userId)
        {
			IEnumerable<Invitation> invitations = await _shoppingListBL.GetInvitationsByUserIdAsync(userId);
            return Ok(invitations);
        }
    }
}
