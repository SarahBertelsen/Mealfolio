using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
    public class GetListsIntegrationTests : IAsyncLifetime
    {
        private WebApplicationFactory<Mealfolio.API.Program> _factory;

        private UserAccess _userAccess;

		public async Task InitializeAsync()
		{
			_factory = new WebApplicationFactory<Mealfolio.API.Program>();
            HttpClient client = _factory.CreateClient();

            await AuthHelper.AuthorizeClient(client);

            _userAccess = new UserAccess(client);

            ResetDatabase.ResetDataBase();
		}

		public async Task DisposeAsync()
		{
            return;
		}

		[Fact]
        public async Task GetAllShoppingLists_ReturnsCount_ByExitingUserId()
        {
            // Arrange
            //Vi vælger et testId, med en bruger som har 1 liste
            int testUserId = 1;

            // Act
            IEnumerable<ShoppingList?> shoppingLists = await _userAccess.GetAllShoppingListsByUserIdAsync(testUserId);
            // Assert

            Assert.True(shoppingLists.Count() > 0);

        }

		
	}
}
