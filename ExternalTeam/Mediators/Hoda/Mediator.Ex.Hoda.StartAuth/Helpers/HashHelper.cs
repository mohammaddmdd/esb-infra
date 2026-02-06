using Microsoft.Extensions.Logging;
using System;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ex.Hoda.StartAuth.Helpers
{
    public static class HashHelper
    {
        public static string ToHashSha3512(this string text, ILogger logger)
        {
            try
            {
                var hashAlgorithm = new Org.BouncyCastle.Crypto.Digests.Sha3Digest(512);

                byte[] input = Encoding.UTF8.GetBytes(text);

                hashAlgorithm.BlockUpdate(input, 0, input.Length);

                byte[] result = new byte[64];
                hashAlgorithm.DoFinal(result, 0);

                string hashString = BitConverter.ToString(result);
                hashString = hashString.Replace("-", "").ToLowerInvariant();

                return hashString;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error HashSha3512", 0);
            }
        }
    }
}
