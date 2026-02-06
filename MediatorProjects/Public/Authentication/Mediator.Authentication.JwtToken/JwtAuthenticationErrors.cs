using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Authentication;

namespace Mediator.Authentication.JwtToken
{
    public static class JwtAuthenticationErrors
    {
        public static AuthenticationProperties NoAuthorizationHeader => Error("SB_JWT_1", ErrorMessages.UnauthorizedRequest, $"NoAuthorizationHeader");
        public static AuthenticationProperties InvalidSignatureAlgorithm => Error("SB_JWT_2", ErrorMessages.UnauthorizedRequest, $"InvalidSignatureAlgorithm");
        public static AuthenticationProperties NoApikeyInToken => Error("SB_JWT_3", ErrorMessages.UnauthorizedRequest, $"NoApikeyInToken");
        public static AuthenticationProperties NotFoundActiveClient(string apiKey) => Error("SB_JWT_4", ErrorMessages.NotFoundActiveClient, $"Not found active Client for apikey:({apiKey})");
        public static AuthenticationProperties InvalidToken => Error("SB_Sign_5", ErrorMessages.UnauthorizedRequest, $"InvalidToken");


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
