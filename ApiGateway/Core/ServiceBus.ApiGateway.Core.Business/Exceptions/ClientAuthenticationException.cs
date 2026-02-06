using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class ClientAuthenticationException : ClientException
    {
        protected ClientAuthenticationException(string errorCode, string logMessage, string userMessage, string userMessageName)
           : base(new ExceptionMessage("SBC_" + errorCode, logMessage, userMessage, userMessageName))
        {
        }

        public static ClientAuthenticationException AuthenticationFailed =>
         new ClientAuthenticationException("12", $"AuthenticationFailed", ErrorMessages.AuthenticationFailed, "AuthenticationFailed");
    }
}
