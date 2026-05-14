using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOs
{
	public class ShoppingListDTO
	{
		public ShoppingListDTO() { }

		// Bliver brugt til CreateShoppingList
        public ShoppingListDTO(string inName, int inOwnerId)
        {
            Id = -1;
            Name = inName;
			Owner = new UserDTO { Id = inOwnerId };
            Orderlines = new List<OrderlineDTO>();
        }
        public ShoppingListDTO(string inName, UserDTO inOwner)
        {
			Id = -1;
            Name = inName;
            Owner = inOwner;
			Orderlines = new List<OrderlineDTO>();
        }

        public ShoppingListDTO(int inId, string inName, UserDTO inOwner, IEnumerable<OrderlineDTO>? inOrderlines)
		{
			Id = inId;
			Name = inName;
			Owner = inOwner;
			Orderlines = inOrderlines;
		}

		public int Id { get; set; }
		public string Name { get; set; }
		public UserDTO Owner { get; set; }
		public IEnumerable<OrderlineDTO>? Orderlines { get; set; }

	}
}
