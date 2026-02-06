using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using System;

namespace ServiceBus.ApiGateway.Business
{
    public static class IdentityExtensions
    {
        public static int GetClientId(this ClaimPrincipal claimsPrincipal)
        {
            return GetClaimInt(claimsPrincipal, Constants.Claims.ClientId);
        }

        public static string GetApiKey(this ClaimPrincipal claimsPrincipal)
        {
            return GetClaim(claimsPrincipal, Constants.Claims.ApiKey);
        }

        private static int GetClaimInt(ClaimPrincipal claimsPrincipal, string claimKey)
        {
            string value = GetClaim(claimsPrincipal, claimKey);
            return Convert.ToInt32(value);
        }

        private static string GetClaim(ClaimPrincipal claimsPrincipal, string claimKey)
        {
            var claim = claimsPrincipal.FindFirst(claimKey);
            if (claim?.Value == null)
            {
                throw ServiceBusServerException.ClaimNotFound(claimKey);
            }

            return claim.Value;
        }
    }
}