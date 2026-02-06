using System.Net;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;

namespace ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions
{
    public class ServerException : FinxException
    {
        public ServerException(ExceptionMessage exceptionMessage, HttpStatusCode httpStatusCode=HttpStatusCode.InternalServerError, params object[] data)
            : base(exceptionMessage, httpStatusCode, data)
        {

        }
    }
}
