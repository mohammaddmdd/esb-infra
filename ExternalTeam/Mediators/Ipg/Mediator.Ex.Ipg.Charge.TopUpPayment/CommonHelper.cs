using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ex.Ipg.Charge.TopUpPayment
{
    public static class CommonHelper
    {
        public static string HashSha256(this string data, ILogger logger)
        {
            try
            {
                using (var sha256Hash = SHA256.Create())
                {
                    var bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(data));
                    var builder = new StringBuilder();
                    foreach (var b in bytes)
                        builder.Append(b.ToString("x2"));
                    return builder.ToString();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error HashSha256", 0);
            }
        }

        public static string Mask(this string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }
    }
}
