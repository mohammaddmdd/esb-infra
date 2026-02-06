using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.IPG.ThidPartyPayment.Helpers
{
    public static class CommonHelper
    {
        public static string Mask(this string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }
       
        public static string HashSha256(this string data, ILogger logger)
        {
            try
            {
                using (var sha = SHA256.Create())
                {
                    var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(data));
                    var stringBuilder = new StringBuilder();

                    foreach (var item in bytes)
                        stringBuilder.Append(item.ToString("x2"));

                    return stringBuilder.ToString();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error HashSha256", 0);
            }
        }
    }
}
