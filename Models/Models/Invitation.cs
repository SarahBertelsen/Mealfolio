using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
	public class Invitation
	{
		public Invitation() { }
		public Invitation(int inId, ShoppingList inShoppingList, User inUser)
		{
			Id = inId;
			ShoppingList = inShoppingList;
			User = inUser;
		}
		public int Id { get; set; }
		public ShoppingList? ShoppingList { get; set; }
		public User? User { get; set; }
	}
}
