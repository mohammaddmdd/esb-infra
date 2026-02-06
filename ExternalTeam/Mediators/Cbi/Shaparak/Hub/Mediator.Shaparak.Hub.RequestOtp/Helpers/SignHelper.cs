using System;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using Mediator.Shaparak.Hub.RequestOtp.Shares;
using Mediator.Shaparak.Hub.RequestOtp.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Shaparak.Hub.RequestOtp.Helpers
{
    public static class SignHelper
    {
        public static byte[] SignSha256(byte[] data, string xmlString, ILogger logger)
        {
            try
            {
                var privateKey = string.Empty;
                byte[] signData;
                using (var rsa = new RSACryptoServiceProvider(MediatorConst.KeySize))
                {
                    rsa.FromXmlString(xmlString);
                    signData = rsa.SignData(data, CryptoConfig.MapNameToOID(MediatorConst.CryptoAlgorithmName));
                }
                return signData;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInSign", (int)RsCodeType.ErrorInSignMessage);
            }
        }
    }
}
