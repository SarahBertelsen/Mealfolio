using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using Mealfolio.WebClient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Mealfolio.WebClient.Controllers
{
    public class ShoppingListController : Controller
    {
        private readonly IShoppingListAccess _shoppingListAccess;
        private readonly IOrderlineAccess _orderlineAccess;
        private readonly IProductAccess _productAccess;
        private readonly IUserAccess _userAccess;

        public ShoppingListController(IShoppingListAccess shoppingListAccess, IOrderlineAccess orderlineAccess, IProductAccess productAccess, IUserAccess userAccess)
        {
            _shoppingListAccess = shoppingListAccess;
            _orderlineAccess = orderlineAccess;
            _productAccess = productAccess;
            _userAccess = userAccess;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int userId = GetIdCookie();
            if(userId == -1)
            {
                return RedirectToAction("Login", "Account");
            }
            string jwt = GetJWTCookie();
            IEnumerable<ShoppingList?> shoppingLists;
            IEnumerable<Invitation?> invitations;
            _shoppingListAccess.AddAuthentication(jwt);
            _userAccess.AddAuthentication(jwt);

            try
            {
                shoppingLists = await _userAccess.GetAllShoppingListsByUserIdAsync(userId);
            }
            catch
            {
                shoppingLists = new List<ShoppingList>();
            }

            try
            {
                invitations = await _shoppingListAccess.GetInvitationsByUserIdAsync(userId);
            }
            catch
            {
                invitations = new List<Invitation>();

            }

            ShoppingListIndexViewModel viewModel = new ShoppingListIndexViewModel
            {
                ShoppingLists = shoppingLists,
                PendingInvitations = invitations,
                UserId = userId,
                JsonWebToken = GetJWTCookie()
            };
            return View(viewModel);
        }

        /*
        Opretter en ny indkøbsliste og sender den til API Access, hvis det lykkedes,
        bliver brugeren sendt tilbage til oversigten over indkøbslister,
        hvor den nye indkøbsliste nu burde være at finde.
        Vi bruger TempData til at tjekke, om oprettelsen lykkedes,
        og viser  en besked i oversigten over indkøbslister og sender os tilbage til Index action, 
        hvor vi kan se alle indkøbslister for den pågældende bruger
        */
        [HttpPost]
        public async Task<IActionResult> CreateList(string name, int ownerId)
        {
            string jwt = GetJWTCookie();
            _shoppingListAccess.AddAuthentication(jwt);
            try
            {
                ShoppingListDTO sDTO = new ShoppingListDTO(name, ownerId);
                await _shoppingListAccess.PostAsync(sDTO);
                TempData["CreateSuccess"] = true;
            }
            catch (Exception ex)
            {
                TempData["CreateSuccess"] = false;
                throw new ShoppingListCreationException("Der opstod en fejl ved oprettelse af indkøbslisten... Prøv igen.");
                
            }
            return RedirectToAction("Index", new { userId = ownerId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteShoppingListOrderline(int orderlineId, int shoppingListId, int userId)
        {
			string jwt = GetJWTCookie();
			_shoppingListAccess.AddAuthentication(jwt);
			try
            {
                await _shoppingListAccess.DeleteOrderlineAsync(orderlineId);
            }
            catch (Exception ex)
            {
                throw new OrderlineException("Der opstod en fejl ved sletning af produktet fra indkøbslisten... Prøv igen.");
            }
            return RedirectToAction("Index", new { userId = userId });
        }

        [HttpPost]
        public async Task<IActionResult> AddOrderlineToShoppingList(int shoppingListId, string productName, int qty, int userId)
        {
			string jwt = GetJWTCookie();
			_productAccess.AddAuthentication(jwt);
            _orderlineAccess.AddAuthentication(jwt);
			try
            {
                Product? product = await _productAccess.GetProductByNameAsync(productName);
                if (product == null)
                {
                    TempData["OrderlineError"] = $"Produktet '{productName}' findes ikke i databasen.";
                    return RedirectToAction("Index", new { userId = userId });
                }
                ProductDTO productDTO = new ProductDTO(product.Id, product.Name, product.Category, product.MeasurementUnit, product.Price, product.AvgDuration);
                OrderlineDTO orderlineDTO = new OrderlineDTO(null, qty, productDTO);
                await _orderlineAccess.PostOrderlineAsync(orderlineDTO, shoppingListId);
            }
            catch (Exception ex)
            {
                TempData["OrderlineError"] = "Der opstod en fejl ved tilføjelse af produktet til indkøbslisten. Prøv igen.";
            }
            return RedirectToAction("Index", new { userId = userId });
        }

        [HttpPost]
        public async Task<IActionResult> SendShoppingListInvitationByMail(int shoppingListId, string userMail, int userId)
        {
			string jwt = GetJWTCookie();
			_shoppingListAccess.AddAuthentication(jwt);
			try
            {
                await _shoppingListAccess.PostShoppingListInvitationAsync(shoppingListId, userMail);
                TempData["InvitationSuccess"] = true;

            }
            catch (Exception ex)
            {
                TempData["InvitationSuccess"] = false;
                throw new ShoppingListInvitationException("Der opstod en fejl ved afsendelse af invitationen... Prøv igen.");
            }
            return RedirectToAction("Index", new { userId = userId });
        }
        [HttpPost]
        public async Task<IActionResult> AcceptShoppingListInvitationAsync(int invitationId, int shoppingListId, int userId)
        {
			string jwt = GetJWTCookie();
			_shoppingListAccess.AddAuthentication(jwt);
			User dummyUser = new User(userId, "dummy", "dummy", "dummy", "dummy", "RegUser");
            ShoppingList dummyShoppingList = new ShoppingList(shoppingListId, "dummy", dummyUser, new List<Orderline>());

            Invitation invitation = new Invitation(invitationId, dummyShoppingList, dummyUser);

            //Invitation invitation = new Invitation
            //         {
            //             Id = invitationId,
            //             ShoppingList = new ShoppingList { Id = shoppingListId },
            //             User = new User{ Id = userId }
            //         };

            try
            {
                await _shoppingListAccess.AcceptShoppingListInvitationAsync(invitation);
            }
            catch (Exception ex)
            {
                throw new ShoppingListInvitationException("Der opstod en fejl ved accept af invitationen... Prøv igen.");
            }
            return RedirectToAction("Index");
        }

        private string GetJWTCookie()
        {
            string? token = Request.Cookies["jwt"];
            if (token == null)
            {
                return null;
            }
            return token;
        }

        private int GetIdCookie()
        {
            int id;
            try
            {
                id = int.Parse(Request.Cookies["userId"]);

            }
            catch
            {
                id = -1;
            }
            return id;
        }
    }
}