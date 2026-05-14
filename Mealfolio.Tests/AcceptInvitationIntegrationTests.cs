using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
	public class AcceptInvitationIntegrationTests : IAsyncLifetime
	{
		private WebApplicationFactory<Mealfolio.API.Program> _factory;
		private ShoppingListAccess _shoppingListAccess;

		public async Task InitializeAsync()
		{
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
		public async Task AcceptInvitationAddsUserToShoppingListUsers()
		{
			// Assumes invitation 1 exist and is from list 1 to user 2
			// Arrange


			int invitationId = 1;
			int listId = 1;
			int userId = 2;
			
			

			User dummyUser = new User(userId, "dummy", "dummy", "dummy", "dummy", "RegUser");
			ShoppingList dummyShoppingList = new ShoppingList(listId, "dummy", dummyUser, new List<Orderline>());

			Invitation invitation = new Invitation(invitationId, dummyShoppingList, dummyUser);

			//Invitation invitation = new Invitation
			//{
			//    Id = 1,
			//    ShoppingList = new ShoppingList { Id = 1 },
			//    User = new User { Id = 2 },
			//};

			//Assert
			Exception exception = await Record.ExceptionAsync(async () => await _shoppingListAccess.AcceptShoppingListInvitationAsync(invitation));
			Assert.Null(exception); //ingen exception = success;
		}

		
	}
}
