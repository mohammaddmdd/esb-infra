using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Headers;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.Security.Cryptography;

namespace ServiceBus.ApiGateway.Business.Headers
{
    public class FlagSystemHeaderResolver : ISystemHeaderResolver
    {
        private readonly string xmlPrivateKey;
        private readonly ISignatureUtil signatureUtil;

        public FlagSystemHeaderResolver(FlagOptions flagOptions, ISignatureUtil signatureUtil)
        {
            xmlPrivateKey = flagOptions.XmlPrivateKey;
            this.signatureUtil = signatureUtil;
        }

        public string GetHeaderValue(RequestContext requestContext)
        {
            if (string.IsNullOrEmpty(xmlPrivateKey))
                throw ServiceBusServerException.NotConfigedFlagPrivateKeyPath();

            using (var rsa = new RSACryptoServiceProvider())
            {
                string date = DateTime.Now.ToString();
                rsa.FromXmlString(xmlPrivateKey);
                var signedValue = signatureUtil.SignDataBase64(date, rsa);
                return $"{date},{signedValue}";
            }

        }
    }
}