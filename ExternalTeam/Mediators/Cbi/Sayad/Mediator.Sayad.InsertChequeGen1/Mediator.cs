using Mediator.Sayad.InsertChequeGen1.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Xml;

namespace Mediator.Sayad.InsertChequeGen1
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (string.IsNullOrEmpty(body))
                    throw new MediatorException("BodyNull", 1038);

                var xmlDoc = new XmlDocument
                {
                    PreserveWhitespace = true
                };
                xmlDoc.LoadXml(body);

                //var privateKeyThumpPrint = dispatcherMessage.ApiOptions["Ex-SayadCertificate-PrivateKey"];

                var sayadPfxPrivate = CommonHelper.GetConfig(dispatcherMessage, "SayadPfxPrivate");
                var sayadPfxPublic = CommonHelper.GetConfig(dispatcherMessage, "SayadPfxPublic");
                var sayadCertPass = CommonHelper.GetConfig(dispatcherMessage, "SayadCertPass");

                
                var rawPfxPrivate = Convert.FromBase64String(sayadPfxPrivate);
                var certificatePrivate = new X509Certificate2(
                    rawPfxPrivate,
                    sayadCertPass,
                    X509KeyStorageFlags.Exportable
                );
                var signMsg = EncryptionHelper.SignData(xmlDoc, certificatePrivate, logger);

               // var publicKeyThumpPrint = dispatcherMessage.ApiOptions["Ex-SayadCertificate-PublicKey"];
               // var certificatePublic = await CertificateManager.ManageCertificate(sayadPfxPublic, cacheService, logger);

               
                var rawPfxPublic = Convert.FromBase64String(sayadPfxPublic);
                var certificatePublic = new X509Certificate2(
                    rawPfxPublic,
                    sayadCertPass,
                    X509KeyStorageFlags.Exportable
                );
                var encMsg = EncryptionHelper.EncryptData(xmlDoc, certificatePublic, logger);

                using var sw = new StringWriter();
                using var writer = new XmlTextWriter(sw);
                writer.Formatting = Formatting.Indented;
                encMsg.WriteTo(writer);
                dispatcherMessage.EndPointResponse = sw.ToString();

                dispatcherMessage.ContentType = "application/xml";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
