using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
    public class OrderlineException : Exception
    {
        public OrderlineException(string message) : base(message)
        {
            
        }

        public OrderlineException(string message, Exception innerException) : base(message, innerException)
        {
            
        }
    }
}
