using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
	public class GetInvitationsByUserIdTest : IAsyncLifetime
	{
		private WebApplicationFactory<Mealfolio.API.Program> _factory;
		private const string TEST_DATABASE_CONNECTION_STRING = "Server=localhost;Database=TestMealfolio;User Id=sa;Password=secret2025*;TrustServerCertificate=True;";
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
		public async Task GetInvitationsByUserId()
		{
			//Arrange
			// assumes user with id 2 has at least 1 pending invite
			int userId = 2;

			//Act
			IEnumerable<Invitation> invitations = new List<Invitation>();

			invitations = await _shoppingListAccess.GetInvitationsByUserIdAsync(userId);

			//Assert
			Assert.True(invitations.Any()); //ingen exception = success

		}

		
	}
}
