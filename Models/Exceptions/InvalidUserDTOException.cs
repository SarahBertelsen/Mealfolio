using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
	public class InvalidUserDTOException : Exception
	{
		public InvalidUserDTOException(string message) : base(message)
		{
		}
		public InvalidUserDTOException(string message, Exception ex) : base(message, ex)
		{
		}
	}
}
