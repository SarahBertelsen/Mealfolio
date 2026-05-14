using Dapper;
using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Mealfolio.DataAccess.DataAccess
{
    public class OrderlineDB : IOrderlineDAO
    {
        //Lokal database forbindelse
        private readonly string _connectionString;
        private readonly IProductDAO _productDAO;

        public OrderlineDB(IConfiguration configuration, IProductDAO productDAO)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _productDAO = productDAO;
        }

        public OrderlineDB(string connectionString, IProductDAO productDAO)
        {
            _connectionString = connectionString;
            _productDAO = productDAO;
        }

        /* Gammel metode som blev brugt til at tilføje en Orderline til en ShoppingList via ShoppingListDB
        //public Orderline CreateOrderline(Product product, int qty)
        //{
        //    string queryString = "INSERT INTO Orderlines (ProductId, Qty) OUTPUT INSERTED.Id VALUES (@ProductId, @Qty)";
        //    using (SqlConnection con = new SqlConnection(_connectionString))
        //    {
        //        int newId = con.QuerySingle<int>(queryString, new
        //        {
        //            ProductId = product.Id,
        //            Qty = qty
        //        });
        //        return new Orderline(newId, qty, product);
        //    }
        //}

        /**
         * Two possible returns:
         * An Orderline object (if the id matches an orderline)
         * Null (if there is found no match on the id)
         */
        public Orderline? GetOrderlineById(int id)
        {
            string queryString = "SELECT Id, ProductId, Qty FROM Orderlines WHERE Id = @id";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                OrderlineRow? olR = con.QueryFirstOrDefault<OrderlineRow>(queryString, new { id });
                if(olR == null)
                    return null;

                Product? product = _productDAO.GetProductById(olR.ProductId);
                Orderline ol = new Orderline(olR.Id, olR.Qty, product);
                return ol;
            }
        }

        //Get all orderlines that are connected to a shopping list by the shopping list id
        public IEnumerable<Orderline> GetOrderlinesByShoppingListId(int shoppingListId)
        {
            string queryString = """
				SELECT o.Id FROM Orderlines o
				JOIN ShoppingListOrderlines slo ON slo.OrderlineId = o.Id
				WHERE slo.ListId = @shoppingListId;
				""";

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                IEnumerable<int> olIds = con.Query<int>(queryString, new { shoppingListId });
                List<Orderline> orderlines = new List<Orderline>();
                foreach (int olId in olIds)
                {
                    Orderline? orderline = GetOrderlineById(olId);
                    if (orderline != null)
                    {
                        orderlines.Add(orderline);
                    }
                }
                return orderlines;
            }
        }

        public void UpdateOrderline(Orderline ol)
        {
            string queryString = "UPDATE Orderlines SET ProductId = @ProductId, Qty = @Qty";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Execute(queryString, ol);
            }
        }
        private class OrderlineRow()
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public int Qty { get; set; }
        }
    }
}