using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class GetProductByNameException : Exception
	{
		public GetProductByNameException(string message) : base(message)
		{
		}
		public GetProductByNameException(string message, Exception ex) : base(message, ex)
		{
		}
	}
}
