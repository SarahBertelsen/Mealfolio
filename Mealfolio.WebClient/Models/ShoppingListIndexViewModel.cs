using Mealfolio.Models.Models;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Mealfolio.WebClient.Models
{
    public class ShoppingListIndexViewModel
    {
        public ShoppingListIndexViewModel(){}

        public IEnumerable<ShoppingList?>? ShoppingLists{  get; set; }
        public int UserId { get; set; }
        public string? ErrorMessage { get; set; }
        public bool? CreateSuccess { get; set; }
        public string? OrderlineError { get; set; }

        public string? JsonWebToken { get; set; }

        public IEnumerable<Invitation?>? PendingInvitations { get; set; }

	}
}
