using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class GetShoppingListsByUserException : Exception
	{
		public GetShoppingListsByUserException(string message, Exception ex) : base(message, ex)
		{
		}
	}

}
