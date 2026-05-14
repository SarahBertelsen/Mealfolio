using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class ShoppingListCreationException : Exception
	{
		public ShoppingListCreationException(string message) : base(message)
		{
		}
	}
}
