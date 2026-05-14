using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DataAccess.DataAccess
{
    public interface IShoppingListDAO
    {

        public void CreateNewShoppingList(string name, int ownerId);
        public void CreateShoppingListInvitation(int listId, int userId);
        public void DeleteShoppingListInvitation(int listId, int userId);

        public ShoppingList GetShoppingListByShoppingListId(int id);

        public IEnumerable<ShoppingList> GetAllShoppingListsByUserId(int userId);

        public void AddOrderlineToShoppingList(int shoppingListId, Orderline orderline);
        public void DeleteOrderlineFromShoppingList(int orderlineId);


        public void AcceptShoppingListInvitation(Invitation invitation);

        public bool InvitationExists(int shoppingListId, int userId);
        public Task<IEnumerable<Invitation>> GetInvitationsByUserIdAsync(int userId);
    }
}
