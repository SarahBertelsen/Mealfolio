using Mealfolio.WebClient.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.Models.Models;
using Mealfolio.DTOs.DTOs;


namespace Mealfolio.WebClient.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserAccess _userAccess;

        public UserController(IUserAccess userAccess)
        {
            _userAccess = userAccess;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetUserById(int id)
        {
            User user = await _userAccess.GetUserByIdAsync(id);
            if (user == null) {
                return NotFound();
            }
            return Json(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserDTO userDTO)
        {
            User? newUser = await _userAccess.PostUserAsync(userDTO);
            if (newUser == null)
            {
                return BadRequest();
            }
            return Json(newUser);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser (User user)
        {
            await _userAccess.PutUserAsync(user);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _userAccess.DeleteUserByIdAsync(id);
            return Ok();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
