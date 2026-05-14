using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
	public class ShoppingList
	{
		public ShoppingList() { }

        public ShoppingList(string inName, User inOwner)
        {
			Id = -1;
			Name = inName;
            Owner = inOwner;
			Orderlines = new List<Orderline>();
			Members = new List<User>();
        }
		public ShoppingList(int inId, string inName, User inOwner, IEnumerable<Orderline>? inOrderlines)
		{
			Id = inId;
			Name = inName;
			Owner = inOwner;
			Orderlines = inOrderlines;
			Members = new List<User>();
		}
		public ShoppingList(int inId, string inName, User inOwner, IEnumerable<Orderline>? inOrderlines, IEnumerable<User>? inMembers)
		{
			Id = inId;
			Name = inName;
			Owner = inOwner;
			Orderlines = inOrderlines;
			Members = inMembers;
		}

        public string Name { get; set; }
		public User Owner { get; set; }
		public int Id { get; set; }
        public IEnumerable<Orderline>? Orderlines { get; set; }
		public IEnumerable<User>? Members { get; set; }

	}
}
