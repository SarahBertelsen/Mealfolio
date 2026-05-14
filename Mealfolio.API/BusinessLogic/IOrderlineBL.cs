using Mealfolio.DTOs.DTOs;

namespace Mealfolio.API.BusinessLogic
{
    public interface IOrderlineBL
    {
        public bool IsValid(OrderlineDTO orderlineDTO);
        public bool IsValidQty(int qty);
        public bool IsValidProduct(ProductDTO productDTO);
        public void DeleteOrderlineFromShoppingList(int orderlineId);
        public void AddOrderlineToShoppingList(int shoppingListId, OrderlineDTO orderlineDTO);
        public bool ProductExists(string productName);

    }
}
