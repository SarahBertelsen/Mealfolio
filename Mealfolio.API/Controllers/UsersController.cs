
using Mealfolio.API.BusinessLogic;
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

    public class UsersController : ControllerBase
    {
        private readonly IUserBL _userBL;

        public UsersController(IUserBL userBL)
        {
            _userBL = userBL;
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            IEnumerable<User> allUsers = _userBL.GetAllUsers();
            return Ok(allUsers);
        }

        [HttpGet("{userId}")]
        public IActionResult GetUserById(int userId)
        {
            User? user = _userBL.GetUserById(userId);
            return Ok(user);
        }

        [HttpGet("{userId}/listcount")]
        public IActionResult GetListCountByUserId(int userId)
        {
            int count = _userBL.GetListCountByUserId(userId);
            return Ok(count);
        }

        [HttpPost]
        public IActionResult CreateUser(UserDTO userDTO)
        {
            User user = UserDTOConvert.GetUser(userDTO);
            User databaseUser = _userBL.CreateUser(user.FName, user.LName, user.Mail, user.Phone, user.Role);
            return Ok(databaseUser);
        }

        [HttpGet("mail/{mail}")]
        public IActionResult GetUserByMail(string mail)
        {
            User? user = _userBL.GetUserByMail(mail);
            return Ok(user);
        }

        [HttpPut]
        public IActionResult Put([FromBody] User user)
        {
           _userBL.UpdateUser(new UserDTO(user.FName, user.LName, user.Mail, user.Phone, user.Role));
           return Ok();
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUserByIdAsync(int userId)
        {
            try
            {
                await _userBL.DeleteUserByIdAsync(userId);
                return Ok();
            }
            catch (ArgumentException) { return NotFound("Brugeren findes ikke..."); }
            catch (Exception) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
        }

        /*ShoppingLists*/
        //Henter alle indkøbslister for en given bruger (kun med navnene på listen)
        [HttpGet("{userId}/shoppinglist")]
        public IActionResult GetShoppingListByUserId(int userId)
        {
            try
            {
                IEnumerable<ShoppingListDTO> shoppingListDTOs = _userBL.GetShoppingListsByUserId(userId);
                return Ok(shoppingListDTOs);
            }
            catch (ArgumentException) { return BadRequest("Ugyldigt bruger-id..."); }
            catch (Exception) { return StatusCode(500, "Der opstod en uventet fejl på serveren..."); }
        }

    }
}
