using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Linq;
using System.Reflection.Metadata;
using System.Xml.Linq;
using Assert = Xunit.Assert;

namespace Mealfolio.Tests
{
	public class CreateListIntegrationTest : IAsyncLifetime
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

		public CreateListIntegrationTest()
		{
			//factory sørger for at API'en startes op i testmiljøet, så vi kan sende HTTP requests til den
			_factory = new WebApplicationFactory<Mealfolio.API.Program>();
			_shoppingListAccess = new ShoppingListAccess(_factory.CreateClient());
			ResetDatabase.ResetDataBase();
		}

		[Fact]
		public async Task CreateListTest_ReturnsShoppingList_WhenValid()
		{
			// Arrange
			int testUserId = 1;
			string testName = "Min indkøbsliste";

			UserDTO userDTO = new UserDTO(testUserId, "Ole", "Olesen", "ole@mail.dk", "12345678", "RegUser");
			//ShoppingListDTO shoppingListDTO = new ShoppingListDTO(testName, userDTO);

			ShoppingListDTO shoppingListDTO = new ShoppingListDTO(testName, testUserId);

			// Act & Assert
			Exception exception = await Record.ExceptionAsync(async () => await _shoppingListAccess.PostAsync(shoppingListDTO));
			Assert.Null(exception); // ingen exception = success
		}

		[Fact]
		public async Task CreateListTest_ThrowsException_WhenNameIsEmpty()
		{
			// Arrange
			int testId = 1;

			UserDTO userDTO = new UserDTO(testId, "Ole", "Olesen", "ole@email.dk", "12345678", "RegUser");
			ShoppingListDTO shoppingListDTO = new ShoppingListDTO("", userDTO); // tomt navn

			// Act & Assert
			await Assert.ThrowsAsync<ShoppingListCreationException>(async () => await _shoppingListAccess.PostAsync(shoppingListDTO));
		}

	}
}
