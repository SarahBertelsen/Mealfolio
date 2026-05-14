using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mealfolio.DataAccess.DataAccess
{
    public interface IProductDAO
    {

        public Product CreateNewProduct(string name, Category category, decimal price, int avgDuration, MeasurementUnit measurementUnit);

        public Product? GetProductById(int id);
        public Product? GetProductByName(string name);

        public void UpdateProduct(Product product);

        public void DeleteProduct(int id);
    }
}
