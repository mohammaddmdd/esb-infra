using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace ServiceBus.ApiGateway.Infra.Authentication.CIF
{
    public static class CIFAuthenticationErrors
    {
        public static AuthenticationProperties NoNickname => Error("SB_CIF_1", Core.Business.ErrorMessages.UnauthorizedRequest, $"NoNickname");
        public static AuthenticationProperties NoPassword => Error("SB_CIF_2", Core.Business.ErrorMessages.UnauthorizedRequest, $"NoPassword");
        public static AuthenticationProperties NotFoundActiveClient(string nickname) => Error("CIF_Sign_3",
            Core.Business.ErrorMessages.NotFoundActiveClient, $"Not found active Client for nickname:({nickname})");


        private static AuthenticationProperties Error(string errorCode, string errorMessage, string logMessage)
        {
            AuthenticationProperties properties = new AuthenticationProperties();
            properties.Items.Add("ErrorCode", errorCode);
            properties.Items.Add("ErrorMessage", errorMessage) ;
            properties.Items.Add("LogMessage", logMessage) ;
            return properties;
        }


    }
}
