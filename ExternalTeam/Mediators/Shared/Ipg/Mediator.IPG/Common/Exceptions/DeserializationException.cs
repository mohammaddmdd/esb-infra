using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Exceptions
{
    public class DeserializationException : Exception
    {
        public DeserializationException(){}

        public DeserializationException(string message, Exception innerException) : base (message, innerException)
        {}
    }
}
