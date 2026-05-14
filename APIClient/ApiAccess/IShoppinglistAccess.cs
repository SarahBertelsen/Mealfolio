using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;

namespace Mealfolio.APIAccess.ApiAccess
{
    public interface IShoppingListAccess
    {
        public Task PostAsync(ShoppingListDTO shoppingListDTO);
        public Task PostShoppingListInvitationAsync(int listId, string userEmail);
        public Task AcceptShoppingListInvitationAsync(Invitation invitation);
        public Task<IEnumerable<Invitation>> GetInvitationsByUserIdAsync(int userId);
        public Task DeleteOrderlineAsync(int orderlineId);
		public void AddAuthentication(string token);
	}
}
