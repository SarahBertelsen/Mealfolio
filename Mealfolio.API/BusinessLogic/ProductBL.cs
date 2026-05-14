using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;

namespace Mealfolio.API.BusinessLogic
{
    public class ProductBL : IProductBL
    {
        private readonly IProductDAO _productDAO;

        public ProductBL(IProductDAO productDAO)
        {
            _productDAO = productDAO;
        }
        public ProductDTO GetProductByName(string name)
        {
            Product? product = _productDAO.GetProductByName(name);
            IsValid(product);
            ProductDTO productDTO = ProductDTOConvert.GetProductDTO(product);
            return productDTO;
        }

        /* Business logic helpers */
        private bool IsValid(Product product)
        {
            if (product == null)
            {
                throw new ProductException("ProduktDTO kunne ikke findes...");
            }

            if (!ValidationHelper.IsValidNameProductAndList(product.Name))
                return false;

            return true;
        }

    }
}
