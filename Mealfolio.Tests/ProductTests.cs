using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Mealfolio.Tests
{
	public class ProductTests : IAsyncLifetime
    {
		private const string TEST_DATABASE_CONNECTION_STRING = "Server=localhost;Database=TestMealfolio;User Id=sa;Password=secret2025*;TrustServerCertificate=True;";
		private readonly ProductDB _productDB;
        private WebApplicationFactory<Mealfolio.API.Program> _factory;
        private ProductAccess _productAccess;

        public async Task InitializeAsync()
        {
            _factory = new WebApplicationFactory<Mealfolio.API.Program>();
            HttpClient client = _factory.CreateClient();

            await AuthHelper.AuthorizeClient(client);

            _productAccess = new ProductAccess(client);
            ResetDatabase.ResetDataBase();
        }
        public ProductTests()
		{
			_productDB = new ProductDB(TEST_DATABASE_CONNECTION_STRING);
			ResetDatabase.ResetDataBase();
		}

		[Fact]
		public async Task GetProductById_ExistingProduct_UnitTest()
		{
			// Arrange
			// Assuming a product of id 1 exists
			int testProductId = 1;

			// Act
			Product? product = _productDB.GetProductById(testProductId);
			// Assert

			Assert.NotNull(product);

		}

		[Fact]
		public async Task GetProductByName_ExistingProduct_IntegrationTest()
		{
			// Arrange
			// Assuming a product of name "Test Produkt" exists
			string testProductName = "Test Produkt";

			// Act
			Product? product = await _productAccess.GetProductByNameAsync(testProductName);
			
			// Assert
			Assert.NotNull(product);
        }

        public async Task DisposeAsync()
        {
			return;
        }
    }
}
