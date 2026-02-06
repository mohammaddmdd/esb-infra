using System.Net;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;

namespace ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions
{
    public class UnauthorizedException : FinxException
    {
        public UnauthorizedException(ExceptionMessage exceptionMessage, params object[] data)
            : base(exceptionMessage, HttpStatusCode.Unauthorized, data)
        {
        }
    }
}
