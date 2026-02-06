using System.Net;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;

namespace ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions
{
    public class ClientException : FinxException
    {
        public ClientException(ExceptionMessage exceptionMessage,HttpStatusCode statusCode= HttpStatusCode.BadRequest, params object[] data)
            : base(exceptionMessage, statusCode, data)
        {
        }
    }
}