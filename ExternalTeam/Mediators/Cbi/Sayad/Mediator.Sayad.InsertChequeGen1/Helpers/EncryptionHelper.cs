using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Mediator.Sayad.InsertChequeGen1.Helpers
{
    public static class EncryptionHelper
    {
        public static XmlDocument SignData(XmlDocument xmlDoc, X509Certificate2 certificate, ILogger logger)
        {
            try
            {
                using var rsaKey = certificate.GetRSAPrivateKey();
                return SignXml(xmlDoc, rsaKey, logger);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("SignDataProblem", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
       
        public static XmlDocument EncryptData(XmlDocument xmlDoc, X509Certificate2 certificate, ILogger logger)
        {
            try
            {
                var eXml = new EncryptedXml();
                var edElement = new EncryptedData();
                edElement = eXml.Encrypt(xmlDoc.DocumentElement, certificate);
                EncryptedXml.ReplaceElement(xmlDoc.DocumentElement, edElement, false);
                return xmlDoc;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("EncryptDataProblem", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static XmlDocument SignXml(XmlDocument xmlDoc, RSA Key, ILogger logger)
        {
            try
            {
                if (xmlDoc == null)
                    throw new Exception("xmlDocNull");
                if (Key == null)
                    throw new Exception("PrivateKeyNull");

                var signedXml = new SignedXml(xmlDoc)
                {
                    SigningKey = Key
                };
                var reference = new Reference
                {
                    Uri = ""
                };
                var env = new XmlDsigEnvelopedSignatureTransform();
                reference.AddTransform(env);
                signedXml.AddReference(reference);
                signedXml.ComputeSignature();
                var xmlDigitalSignature = signedXml.GetXml();
                xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));

                return xmlDoc;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }

        }
    }
}