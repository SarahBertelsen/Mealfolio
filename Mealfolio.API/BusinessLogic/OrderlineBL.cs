using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;

namespace Mealfolio.API.BusinessLogic
{
    public class OrderlineBL : IOrderlineBL
    {
        private readonly IProductDAO _productDAO;
        private readonly IShoppingListDAO _shoppingListDAO;
        private readonly IOrderlineDAO _orderlineDAO;

        public OrderlineBL(IProductDAO productDAO, IShoppingListDAO shoppingListDAO, IOrderlineDAO orderlineDAO)
        {
            _productDAO = productDAO;
            _shoppingListDAO = shoppingListDAO;
            _orderlineDAO = orderlineDAO;
        }

        /* Orderlines */
        public void AddOrderlineToShoppingList(int shoppingListId, OrderlineDTO orderlineDTO)
        {
            if (!this.IsValid(orderlineDTO))
                throw new OrderlineException("Orderline er invalid...");

            Orderline? ol = OrderlineDTOConvert.GetOrderline(orderlineDTO);
            _shoppingListDAO.AddOrderlineToShoppingList(shoppingListId, ol);
        }

        public void DeleteOrderlineFromShoppingList(int orderlineId)
        {
            _shoppingListDAO.DeleteOrderlineFromShoppingList(orderlineId);
        }

        /* Business logic helpers */
        public bool IsValid(OrderlineDTO orderlineDTO)
        {
            if (orderlineDTO == null)
            {
                throw new OrderlineException("Orderline må ikke være null...");
            }

            IsValidProduct(orderlineDTO.ProductDTO);
            IsValidQty(orderlineDTO.Qty);
            return true;
        }

        public bool IsValidProduct(ProductDTO productDTO)
        {
            if (productDTO == null)
            {
                throw new ProductException("Der skal tilføjes minimum ét produkt...");
            }
            if (string.IsNullOrWhiteSpace(productDTO.Name))
            {
                throw new ProductException("Der skal indtastes et navn for produktet...");
            }
            if (!this.ProductExists(productDTO.Name))
            {
                throw new ProductException("Produktet eksisterer ikke i databasen...");
            }
            return true;
        }

        public bool IsValidQty(int qty)
        {
            if (qty <= 0)
            {
                throw new OrderlineException("Mængden skal være større end 0...");
            }
            return true;
        }

        public bool ProductExists(string productName)
        {
            Product? product = _productDAO.GetProductByName(productName);
            if (product == null)
            {
                throw new ProductException("Produktet findes ikke i databasen...");
            }
            return true;
        }
    }
}
