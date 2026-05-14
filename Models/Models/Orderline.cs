using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
	public class Orderline
	{
		public Orderline() { }

		public Orderline(int? id, int inQty, Product inProduct)
		{
			Id = id;
            Qty = inQty;
			Product = inProduct;
		}

		public int? Id { get; set; }
        public int Qty { get; set; }
		public Product Product { get; set; }
	}
}
