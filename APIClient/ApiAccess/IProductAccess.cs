using Mealfolio.Models.Models;

namespace Mealfolio.APIAccess.ApiAccess
{
    public interface IProductAccess
    {
        public Task<Product?> GetProductByNameAsync(string name);
		public void AddAuthentication(string token);
	}
}
