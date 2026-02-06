using System;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using Mediator.Post.AccuratePosition.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Post.AccuratePosition.Helpers
{
    public class SignHelper
    {
        public static byte[] SignData(byte[] data, string privateKey, ILogger logger)
        {
            try
            {
                byte[] signedData;
                using (var rsa = new RSACryptoServiceProvider(MediatorConst.KeySize))
                {
                    rsa.FromXmlString(privateKey);
                    signedData = rsa.SignData(data, CryptoConfig.MapNameToOID(MediatorConst.CryptoAlgorithmName));
                }
                return signedData;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInSign", (int)RsCodeType.ErrorInSignMessage);
            }
        }        
    }
}
