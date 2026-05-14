using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DTOs.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
	public class GetTokenTest : IAsyncLifetime
	{
		private WebApplicationFactory<Mealfolio.API.Program> _factory;
		private AuthAccess? _authAccess;

		public async Task InitializeAsync()
		{
			_factory = new WebApplicationFactory<Mealfolio.API.Program>();
			HttpClient client = _factory.CreateClient();
			_authAccess = new AuthAccess(client);
		}

		public async Task DisposeAsync()
		{
			return;
		}

		[Fact]
		public async Task GetTokenCorrectPasswordTest()
		{
			// Arrange

			// api access password
			string correctPassword = "Passw0rd!Passw0rd!Passw0rd!Passw0rd!";

			// Act
			Exception exception = await Record.ExceptionAsync(async () => await _authAccess.GetTokenAsync(correctPassword));
			Assert.Null(exception); // ingen exception = success
		}

	}
}