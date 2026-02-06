using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Authentication;

namespace Mediator.Authentication.DigitalSignature
{
    public static class SignatureAuthenticationErrors
    {
        public static AuthenticationProperties NoApiKeyHeader => Error("SB_Sign_1", ErrorMessages.UnauthorizedRequest, $"NoApiKeyHeader");
        public static AuthenticationProperties NoSignatureHeader => Error("SB_Sign_2", ErrorMessages.UnauthorizedRequest, $"NoSignatureHeader");
        public static AuthenticationProperties InvalidSignature(string apiKey) => Error("SB_Sign_3", ErrorMessages.UnauthorizedRequest, $"InvalidSignature for ApiKey ({apiKey})");
        public static AuthenticationProperties InvalidPublicKey(int clientId) => Error("SB_Sign_4", ErrorMessages.InvalidPublicKey, $"PublicKey for ClientId ({clientId}) is invalid");
        public static AuthenticationProperties NotFoundActiveClient(string apiKey) => Error("SB_Sign_5", ErrorMessages.NotFoundActiveClient, $"Not found active Client for apikey:({apiKey})");

        private static AuthenticationProperties Error(string errorCode, string errorMessage, string logMessage)
        {
            AuthenticationProperties properties = new AuthenticationProperties();
            properties.Items.Add("ErrorCode", errorCode);
            properties.Items.Add("ErrorMessage", errorMessage);
            properties.Items.Add("LogMessage", logMessage);
            return properties;
        }
    }
}