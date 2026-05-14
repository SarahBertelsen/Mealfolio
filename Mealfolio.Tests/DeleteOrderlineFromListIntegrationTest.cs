using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
	public class DeleteOrderlineFromListIntegrationTest : IAsyncLifetime
	{
		private WebApplicationFactory<Mealfolio.API.Program> _factory;
		private ShoppingListAccess _shoppingListAccess;

		public async Task InitializeAsync()
		{
			//factory sørger for at API'en startes op i testmiljøet, så vi kan sende HTTP requests til den
			_factory = new WebApplicationFactory<Mealfolio.API.Program>();

			HttpClient client = _factory.CreateClient();
			await AuthHelper.AuthorizeClient(client);

			_shoppingListAccess = new ShoppingListAccess(client);
			ResetDatabase.ResetDataBase();
		}

		public async Task DisposeAsync()
		{
			return;
		}

		[Fact]
		public async Task DeleteOrderlineFromShoppingList_WhenOrderlineExists()
		{
			// Arrange
			// assumes orderline with id 1 exists connected to shoppinglist of id 1
			int orderlineId = 1;

			// Act
			Exception exception = await Record.ExceptionAsync(async () => await _shoppingListAccess.DeleteOrderlineAsync(orderlineId));

			// Assert
			Assert.Null(exception); // ingen exception = success
		}

		[Fact]
		public async Task DeleteOrderlineFromShoppingList_WhenOrderlineDoesNotExist()
		{
			// Arrange
			// assumes no orderline exists of with id -1
			int orderlineId = -1;

			// Act

			// Act & Assert
			await Assert.ThrowsAsync<DeleteOrderlineException>(async () => await _shoppingListAccess.DeleteOrderlineAsync(orderlineId));
		}

		
	}
}
