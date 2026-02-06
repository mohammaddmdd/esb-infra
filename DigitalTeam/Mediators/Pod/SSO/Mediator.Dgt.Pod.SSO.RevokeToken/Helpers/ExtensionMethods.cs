using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Text;

namespace Mediator.Dgt.Pod.SSO.RevokeToken.Helpers
{
    public static class ExtensionMethods
    {
        public static string Base64Encode(this string plainText, ILogger logger)
        {
            try
            {
                var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
                plainText = Convert.ToBase64String(plainTextBytes);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_Base64Encode", ex);
            }
            return plainText;
        }
    }
}
