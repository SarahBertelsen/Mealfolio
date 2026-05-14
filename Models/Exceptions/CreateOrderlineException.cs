using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class CreateOrderlineException : Exception
	{
		public CreateOrderlineException(string message) : base(message)
		{
		}
		public CreateOrderlineException(string message, Exception ex) : base(message, ex)
		{
		}
	}
}
