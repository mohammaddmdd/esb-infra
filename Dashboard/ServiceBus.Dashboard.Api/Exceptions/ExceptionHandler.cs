using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Exceptions
{
    public class ExceptionHandler : Exception
    {
        public HttpStatusCode _httpStatusCode;
        public ExceptionHandler(HttpStatusCode httpStatusCode, string message): base(message)
        {
            _httpStatusCode = httpStatusCode;
        }
    }
}
