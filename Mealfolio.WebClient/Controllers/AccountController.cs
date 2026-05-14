using Mealfolio.API.BusinessLogic;
using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Mealfolio.WebClient.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IUserAccess _userAccess;
        private readonly IAuthAccess _authAccess;
        private readonly JWTFactory _jwtFactory;
        private readonly IConfiguration _config;
        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, JWTFactory jwtFactory, IUserAccess userAccess, IAuthAccess authAccess, IConfiguration config)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtFactory = jwtFactory;
            _userAccess = userAccess;
            _authAccess = authAccess;
            _config = config;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string fName, string lName, string email, string phone,  string password)
        {
            IdentityUser idUser = new IdentityUser
            {
                UserName = email,
                Email = email
            };
            IdentityResult result = await _userManager.CreateAsync(idUser, password);
            if (result.Succeeded)
            {
                try
                {
					await _userManager.AddToRoleAsync(idUser, "RegUser");
					string jwt = await GetJWT();
					_userAccess.AddAuthentication(jwt);
					UserDTO userDTO = new UserDTO(fName, lName, email, phone, Role.RegUser);
                    await _userAccess.PostUserAsync(userDTO);
                    TempData["RegisterSuccess"] = true;
                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    await _userManager.DeleteAsync(idUser); // Slet den oprettede IdentityUser, hvis der opstår en fejl ved oprettelsen af UserDTO
                    ModelState.AddModelError("", "Der opstod en fejl under registreringen. Prøv igen senere.");
                    return View("Login");
                }
            }

                    foreach (var error in result.Errors)
            {
                string danishMessage = error.Code switch
                {
                    "PasswordTooShort" => "Adgangskoden skal være mindst 6 tegn.",
                    "PasswordRequiresNonAlphanumeric" => "Adgangskoden skal indeholde mindst ét specialtegn.",
                    "PasswordRequiresLower" => "Adgangskoden skal indeholde mindst ét lille bogstav.",
                    "PasswordRequiresUpper" => "Adgangskoden skal indeholde mindst ét stort bogstav.",
                    "DuplicateUserName" => "Der eksisterer allerede en bruger med denne email.",
                    _ => error.Description
                };
                ModelState.AddModelError("", danishMessage);
            }
            return View("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(email, password, false, false);
            if (result.Succeeded)
            {
                string? jwt = await GetJWT();
                if(jwt == null)
                {
                    ModelState.AddModelError("", "Der opstod en fejl ved login... Prøv igen senere.");
                    return View("Login");
                }

                CookieOptions cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(60)
                };
                _userAccess.AddAuthentication(jwt);
                User? user = await _userAccess.GetUserByMailAsync(email);
                if (user == null)
                {
                    ModelState.AddModelError("", "Der opstod en fejl ved login... Prøv igen senere.");
                    return View("Login");
                }

                Response.Cookies.Append("jwt", jwt, cookieOptions);
                Response.Cookies.Append("userId", user.Id.ToString(), cookieOptions);
                return RedirectToAction("Index", "ShoppingList");

            }
            ModelState.AddModelError("", "Ugyldigt brugernavn eller adgangskode...");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [Authorize]
        public async Task<string?> GetJWT()
        {
            string password = _config["Secret:Password"];
			string token = await _authAccess.GetTokenAsync(password); // spørger authAccess om en token
            return token;
        }
    }
}
