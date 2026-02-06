using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class ASManagerGateException : ClientException
    {
        public ASManagerGateException(string errorCode, string logMessage, string userMessage, string userMessageName, HttpStatusCode statusCode = HttpStatusCode.BadRequest, params object[] data) :
            base(new ExceptionMessage("ASMANAGER_GATEEXCEPTION_" + errorCode, logMessage, userMessage, userMessageName), statusCode, data)
        {

        }

        public static ASManagerGateException NotLoginError(string userMessage, string userMessageName, params object[] data) =>
            new ASManagerGateException("100", "CLIENT_NOT_FOUND", userMessage, userMessageName, HttpStatusCode.NotFound, data);
    }
}
