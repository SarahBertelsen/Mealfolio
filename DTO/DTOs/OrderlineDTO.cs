using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOs
{
	public class OrderlineDTO
	{
		public OrderlineDTO() { }

		public OrderlineDTO(int? id, int inQty, ProductDTO inProduct)
		{
			Qty = inQty;
			ProductDTO = inProduct;
			Id = id;
		}

		public int? Id { get; set; }
		public int Qty { get; set; }
		public ProductDTO ProductDTO { get; set; }
	}
}
