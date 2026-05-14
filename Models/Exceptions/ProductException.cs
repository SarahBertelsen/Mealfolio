using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
    public class ProductException : Exception
    {
        public ProductException(string message) : base(message)
        {
            
        }

        public ProductException(string message, Exception innerException) : base(message, innerException)
        {
            
        }
    }
}
