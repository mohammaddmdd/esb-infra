using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Authentication;

namespace Mediator.Authentication.TaxPayerAuth.Models
{
    public static class TaxPayerAuthAuthenticationErrors
    {
        public static AuthenticationProperties NoTaxPayerAuthHeader => Error("SB_Token_1", ErrorMessages.UnauthorizedRequest, $"NoTaxPayerAuthHeader");

        public static AuthenticationProperties TokenDecryptionException(string token) => Error("SB_Token_3", ErrorMessages.AuthenticationFailed, $"Exception in token Decryption for token ({token})");
        
        public static AuthenticationProperties TokenExpired(string token) => Error("SB_Token_4", ErrorMessages.AuthenticationFailed, $"toke expiration passed for token ({token})");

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
