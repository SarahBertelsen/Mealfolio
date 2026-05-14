using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class DeleteOrderlineException : Exception
	{
		public DeleteOrderlineException(string message) : base(message)
		{
		}
		public DeleteOrderlineException(string message, Exception ex) : base(message, ex)
		{
		}
	}
}
