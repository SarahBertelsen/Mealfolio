using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
    public class InvalidInputException : Exception
    {
        public InvalidInputException(string message) : base(message)
        {
        }
    }
}
