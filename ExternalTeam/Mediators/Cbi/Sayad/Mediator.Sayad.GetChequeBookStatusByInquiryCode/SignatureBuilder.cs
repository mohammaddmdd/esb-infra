using System;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Sayad.GetChequeBookStatusByInquiryCode
{
    internal class SignatureBuilder
    {
        private static string _strSoapNs = "http://schemas.xmlsoap.org/soap/envelope/";
        private static string _strSoapsecNs = "http://schemas.xmlsoap.org/soap/security/2000-12";

        private string GetSoapPerfix(XmlDocument doc)
        {
            var soapPrefix = doc.FirstChild.GetPrefixOfNamespace(_strSoapNs);
            if (!string.IsNullOrEmpty(soapPrefix)) return soapPrefix;

            _strSoapNs = "http://www.w3.org/2003/05/soap-envelope";
            soapPrefix = doc.FirstChild.GetPrefixOfNamespace(_strSoapNs);
            return soapPrefix;
        }

        private XmlNamespaceManager GetNameSpaceManager(XmlDocument doc)
        {
            var ns = new XmlNamespaceManager(doc.NameTable);
            ns.AddNamespace(GetSoapPerfix(doc), _strSoapNs);
            ns.AddNamespace("SOAP-SEC", _strSoapsecNs);
            return ns;
        }

        private void RenderBodyElem(XmlDocument doc, ILogger logger)
        {
            try
            {
                var body = doc.DocumentElement?.SelectSingleNode(@"" + GetSoapPerfix(doc) + ":Body", GetNameSpaceManager(doc)) as XmlElement;
                if (body == null)
                    throw new MediatorException("Body Tag NotFound", 0);
                body.SetAttribute("id", "Body");
            }
            catch (MediatorException me)
            {
                logger.LogWarning(me, me.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private SignedXml RenderSignElem(XmlDocument doc, X509Certificate2 x509Certificate, ILogger logger)
        {
            try
            {
                var signedXml = new SignedXml(doc);
                var keyInfo = new KeyInfo();
                var rsaKey = x509Certificate.GetRSAPrivateKey();
                signedXml.SigningKey = rsaKey;
                signedXml.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";
                var keyInfoData = new KeyInfoX509Data(x509Certificate);
                keyInfo.AddClause(keyInfoData);
                signedXml.KeyInfo = keyInfo;
                signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigExcC14NTransformUrl;
                var reference = new Reference
                {
                    Uri = "#Body"  // reference id=body section in same doc
                };
                reference.AddTransform(new XmlDsigExcC14NTransform());  // required to match doc
                reference.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
                signedXml.AddReference(reference);
                signedXml.ComputeSignature();
                return signedXml;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public static string AddSignatureHeader(string inputXml, X509Certificate2 x509Certificate, ILogger logger)
        {
            try
            {
                var sb = new SignatureBuilder();
                var doc = new XmlDocument();

                doc.LoadXml(inputXml);
                sb.RenderBodyElem(doc, logger);

                var signedElement = sb.RenderSignElem(doc, x509Certificate, logger).GetXml();
                var soapSignature = doc.CreateElement("Signature", _strSoapsecNs);
                soapSignature.Prefix = "SOAP-SEC";
                soapSignature.SetAttribute("MustUnderstand", "", "1");
                soapSignature.AppendChild(signedElement);
                if (doc.DocumentElement != null)
                {
                    var soapHeader = doc.DocumentElement.SelectSingleNode("//" + sb.GetSoapPerfix(doc) + ":Header",
                        sb.GetNameSpaceManager(doc)) as XmlElement;
                    if (soapHeader == null)
                    {
                        soapHeader = doc.CreateElement("Header", _strSoapNs);
                        soapHeader.Prefix = sb.GetSoapPerfix(doc);
                        doc.DocumentElement?.InsertBefore(soapHeader, doc.DocumentElement.ChildNodes[0]);
                    }

                    soapHeader.AppendChild(soapSignature);
                }

                return doc.InnerXml;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
