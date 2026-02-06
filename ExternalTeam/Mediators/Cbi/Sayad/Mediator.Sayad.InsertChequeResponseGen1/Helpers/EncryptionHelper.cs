using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Mediator.Sayad.InsertChequeResponseGen1.Helpers
{
    public static class EncryptionHelper
    {
        public static bool VerifySignData(XmlDocument xmlDoc, X509Certificate2 certificate, ILogger logger)
        {
            try
            {
                using var rsaKey = certificate.GetRSAPublicKey();
                return VerifyXml(xmlDoc, rsaKey, logger);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("VerifySignDataProblem", ex);
                return false;
            }
        }

        public static XmlDocument DecryptData(XmlDocument xmlDoc, ILogger logger)
        {
            try
            {
                var exml = new EncryptedXml(xmlDoc);           
                exml.DecryptDocument();
                return xmlDoc;                               
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("DecryptDataProblem", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        private static bool VerifyXml(XmlDocument xmlDoc, RSA key, ILogger logger)
        {
            try
            {
                var signedXml = new SignedXml(xmlDoc);
                var nodeList = xmlDoc.GetElementsByTagName("Signature");
                if (nodeList.Count <= 0) return false;
                if (nodeList.Count >= 2) return false;
                signedXml.LoadXml((XmlElement)nodeList[0]);
                return signedXml.CheckSignature(key);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("VerifyXmlProblem", ex);
                throw;
            }
        }
    }
}
