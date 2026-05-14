using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;

namespace Mealfolio.API.BusinessLogic
{
    public interface IProductBL
    {
        public ProductDTO GetProductByName(string name);

    }
}
