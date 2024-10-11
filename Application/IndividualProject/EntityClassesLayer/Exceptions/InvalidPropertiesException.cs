using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer.Exceptions
{
    public class InvalidPropertiesException : Exception
    {
        public InvalidPropertiesException(string message) : base(message)
        {
        }
    }
}
