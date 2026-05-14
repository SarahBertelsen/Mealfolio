using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DataAccess.DataAccess
{
    public interface IOrderlineDAO
    {
        public IEnumerable<Orderline> GetOrderlinesByShoppingListId(int shoppingListId);

        public Orderline? GetOrderlineById(int id);

        public void UpdateOrderline(Orderline ol);
    }
}
