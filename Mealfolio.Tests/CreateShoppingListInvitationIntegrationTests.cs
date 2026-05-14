using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.Models.Exceptions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
    public class CreateShoppingListInvitationIntegrationTests : IAsyncLifetime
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

		/*
         * Lambda forklaring:
         * Kører en anonym async metode som tager Record.ExceptionAsync som parameter.
         * Returnerer null, hvis ingen exception kastes
         * Man kunne have skrevet det uden lambda som:
         * asyng Task MinFunktion(){await _shoppingListAccess.PostInvitationAsync(listId, existingEmail)} 
         * await Record.ExceptionAsync(MinFunktion)
         * */
		[Fact]
        public async Task PostInvitationTest_ReturnsSuccess_WhenUserFound()
        {
            //Arrange
            int listId = 2;
            string existingEmail = "ib@email.dk";

            //Act
            Exception exception = await Record.ExceptionAsync(async () => 
                await _shoppingListAccess.PostShoppingListInvitationAsync(listId, existingEmail));

            //Assert
            Assert.Null(exception); //ingen exception = success

        }

        /*
         * Lambda forklaring:
         * Samme princip som ovenstående. Assert.ThrowsAsync kører den anonyme async metode 
         * og forventer en ShoppingListInvitationException.
         */
        [Fact]
        public async Task PostInvitationTest_ThrowsException_WhenUserNotFound()
        {
            //Arrange
            int listId = 1;
            string nonExistingEmail = "ikkeeksisterende@email.com";

            //Act & Assert
            await Assert.ThrowsAsync<ShoppingListInvitationException>(async () => 
                await _shoppingListAccess.PostShoppingListInvitationAsync(listId, nonExistingEmail));
            // Vi forventer en ShoppingListInvitationException, da API'et returnerer NotFound når brugeren ikke findes
        }

		
	}
}
