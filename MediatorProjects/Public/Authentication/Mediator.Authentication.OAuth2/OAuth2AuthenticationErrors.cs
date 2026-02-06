using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Authentication;

namespace Mediator.Authentication.OAuth2
{
    public static class OAuth2AuthenticationErrors
    {
        public static AuthenticationProperties NoOAuth2Header => Error("SB_Token_1", ErrorMessages.UnauthorizedRequest, $"NoOAuth2Header");
        public static AuthenticationProperties InvalidTokenSignature(string ssoId) => Error("SB_Token_2", ErrorMessages.UnauthorizedRequest, $"InvalidSignature for signature ({ssoId})");
        public static AuthenticationProperties TokenDecryptionException(string token) => Error("SB_Token_3", ErrorMessages.AuthenticationFailed, $"Exception in token Decryption for token ({token})");
        public static AuthenticationProperties TokenExpired(string token) => Error("SB_Token_4", ErrorMessages.AuthenticationFailed, $"toke expiration passed for token ({token})");
        public static AuthenticationProperties InvalidSignature(string apiKey) => Error("SB_Sign_3", ErrorMessages.UnauthorizedRequest, $"InvalidSignature for request data ({apiKey})");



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