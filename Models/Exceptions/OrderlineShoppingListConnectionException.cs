using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class OrderlineShoppingListConnectionException : Exception
	{
		public OrderlineShoppingListConnectionException(string message) : base(message)
		{
		}
	}

}
