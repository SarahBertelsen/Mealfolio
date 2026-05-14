using Dapper;
using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Mealfolio.DataAccess.DataAccess
{
	public class ProductDB : IProductDAO
	{
		private readonly string _connectionString;

		public ProductDB(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("DefaultConnection");
		}

		public ProductDB(string connectionString)
		{
			_connectionString = connectionString;
		}

		public Product CreateNewProduct(string name, Category category, decimal price, int avgDuration, MeasurementUnit measurementUnit)
		{
			string convertedCategory = category.ToString();
			string convertedMeasurementUnit = measurementUnit.ToString();
            string queryString = "INSERT INTO Products (Name, Category, MeasurementUnits, Price, AvgDuration) OUTPUT INSERTED.Id VALUES (@name, @category, @measurementUnit, @price, @avgDuration)";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                int newId = con.QuerySingle<int>(queryString, new
                {
                    name,
                    category = convertedCategory,
                    measurementUnit = convertedMeasurementUnit,
                    price,
                    avgDuration
                });
                return new Product(newId, name, category, measurementUnit, price, avgDuration);
            }
        }

		/**
         * Two possible returns:
         * A Product object (if the id matches a product)
         * Null (if there is found no match on the id)
         */
        public Product? GetProductById(int id)
        {
            string queryString = "SELECT Id, Name, Category, MeasurementUnits, Price, AvgDuration FROM Products WHERE Id = @id";
            using(SqlConnection con = new SqlConnection(_connectionString))
            {
                ProductRow? pR = con.QueryFirstOrDefault<ProductRow>(queryString, new { id });
				if(pR == null)
                    return null;
               
				return new Product(pR.Id, pR.Name, pR.Category, pR.MeasurementUnits, pR.Price, pR.AvgDuration);

			}
        }

		public void UpdateProduct(Product product)
		{
			string queryString = "UPDATE Products SET Name = @Name, Category = @Category, MeasurementUnit = @MeasurementUnit, Price = @Price, AvgDuration = @AvgDuration";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				con.Execute(queryString, product);
			}
		}

		public void DeleteProduct(int id)
		{
			string queryString = "DELETE FROM Products WHERE Id = @id";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				con.Execute(queryString, new { id });
			}
		}

		public Product? GetProductByName(string name)
		{
			string queryString = """
				SELECT TOP 1 Id, Name, Category, MeasurementUnits, Price, AvgDuration 
				FROM Products WHERE Name LIKE @name
				ORDER BY LEN(Name)
				""";
				

			string wildcardName = "%" + name + "%";

			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				ProductRow? pR = con.QueryFirstOrDefault<ProductRow>(queryString, new { name = wildcardName });
				if(pR == null) 
					return null;

				return new Product(pR.Id, pR.Name, pR.Category, pR.MeasurementUnits, pR.Price, pR.AvgDuration);
            }
		}
        private class ProductRow()
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string? Category { get; set; }
            public string? MeasurementUnits { get; set; }
            public decimal Price { get; set; }
            public int AvgDuration { get; set; }
        }
    }
}
