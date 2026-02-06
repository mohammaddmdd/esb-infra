using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares;
using System.Collections.Generic;
using Mediator.Shaparak.CardTransferSyncAcquirer.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Shaparak.CardTransferSyncAcquirer.Helpers
{
    public static class CommonHelper
    {
        public static string HashSha256(string data, ILogger logger)
        {
            try
            {
                using (var sha256Hash = SHA256.Create())
                {
                    var bytes = sha256Hash.ComputeHash(data.ConvertToBytes());
                    var builder = new StringBuilder();
                    foreach (var b in bytes)
                        builder.Append(b.ToString("x2"));
                    return builder.ToString();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorHashSha256", (int)RsCodeType.UnknownError);
            }
        }

        public static string MaskData(string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }

        public static DateTime? GetLocalTimeFromUtcByMilliSec(this string input)
        {
            var milliseconds = input.ToSafeLong();
            if (milliseconds == 0)
                return null;
            return (new DateTime(1970, 1, 1)).AddMilliseconds(milliseconds).ToLocalTime();
        }
    }
}
