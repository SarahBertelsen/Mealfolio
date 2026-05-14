using System.Net.Http.Headers;
using System.Xml.Linq;
using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json.Linq;

namespace Mealfolio.Tests
{
    public class PostOrderlineToShoppingListIntegrationTests : IAsyncLifetime
    {
        private WebApplicationFactory<Mealfolio.API.Program> _factory;
        private const string TEST_DATABASE_CONNECTION_STRING = "Server=localhost;Database=TestMealfolio;User Id=sa;Password=secret2025*;TrustServerCertificate=True;";
        private OrderlineAccess? _orderlineAccess;

		public async Task InitializeAsync()
		{
			_factory = new WebApplicationFactory<Mealfolio.API.Program>();
			HttpClient client = _factory.CreateClient();

			await AuthHelper.AuthorizeClient(client);

			_orderlineAccess = new OrderlineAccess(client);
			ResetDatabase.ResetDataBase();
		}

		public async Task DisposeAsync()
		{
            return;
		}

		[Fact]
        public async Task PostOrderlineToShoppingList_WithExistingProduct()
        {
			// Assumes an owner with id 1, attached to a shopping list with id 1 and a product existing with id 1
			// Arrange
			int ownerId = 1;
            int shoppingListId = 1;
            ProductDTO productDTO = new ProductDTO(1, "Test Produkt", Category.Produce, MeasurementUnit.Pieces, 9.99m, 7);

			OrderlineDTO orderline = new OrderlineDTO(1, 1, productDTO);

            // Act & Assert
            Exception exception = await Record.ExceptionAsync(async () => await _orderlineAccess.PostOrderlineAsync(orderline, shoppingListId));
            Assert.Null(exception); //ingen exception = success
        }

	}
}
