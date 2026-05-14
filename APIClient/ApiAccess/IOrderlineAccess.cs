using Mealfolio.DTOs.DTOs;


namespace Mealfolio.APIAccess.ApiAccess
{
    public interface IOrderlineAccess
    {
        public Task PostOrderlineAsync(OrderlineDTO orderlineDTO, int shoppingListId);

		public void AddAuthentication(string token);
	}
}
