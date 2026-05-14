using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;

namespace Mealfolio.API.BusinessLogic
{
    public interface IShoppingListBL
    {
        public void CreateShoppingList(ShoppingListDTO shoppingListDTO);
        public void CreateShoppingListInvitation(int shoppingListId, string email); //Bruges til PostShoppingListInvitation i ShoppingListController i API
        public void AcceptShoppingListInvitation(Invitation invitation); //Bruges til AcceptShoppingListInvitation i ShoppingListController i API
        public Task<IEnumerable<Invitation>> GetInvitationsByUserIdAsync(int userId);
    }
}
