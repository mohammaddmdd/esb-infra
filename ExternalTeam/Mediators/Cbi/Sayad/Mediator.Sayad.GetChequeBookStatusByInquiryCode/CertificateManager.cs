using System;
using ServiceBus.ApiGateway.Core.Business.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Sayad.GetChequeBookStatusByInquiryCode
{
    public class CertificateManager
    {
        private X509Certificate2Collection GetCertificate2CollectionOnLocalMachine(string thumbPrint)
        {
            var certificateCollectionStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            certificateCollectionStore.Open(OpenFlags.ReadOnly);
            return certificateCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, thumbPrint, false);
        }

        private X509Certificate2Collection GetCertificate2CollectionOnCurrentUser(string thumbPrint)
        {
            var certificateCollectionStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            certificateCollectionStore.Open(OpenFlags.ReadOnly);
            certificateCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, thumbPrint, false);
            return certificateCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, thumbPrint, false);

        }

        private async Task<X509Certificate2> GetCertificateAndSaveInRedis(string thumbPrint, IBackendCacheService cacheService, ILogger logger)
        {
            try
            {
                var collection = GetCertificate2CollectionOnLocalMachine(thumbPrint);
                if (collection.Count == 0)
                    collection = GetCertificate2CollectionOnCurrentUser(thumbPrint);

                if (collection == null || collection.Count == 0)
                    throw new MediatorException("CertificateNotFound", 0);

                var cert = collection[0].Export(X509ContentType.Pfx, "1qazZAQ!");
                await cacheService.SetAsync(thumbPrint, cert, null);
                return collection[0];
            }
            catch (MediatorException me)
            {
                logger.LogWarning($"Specified Certificate NotFound:{thumbPrint}");
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public static async Task<X509Certificate2> ManageCertificate(string thumbPrint, IBackendCacheService cacheService, ILogger logger)
        {
            try
            {
                var certManager = new CertificateManager();
                var cachedCertificate = await cacheService.GetKey<byte[]>(thumbPrint);
                X509Certificate2 certificate;
                if (cachedCertificate == null)
                    certificate = await certManager.GetCertificateAndSaveInRedis(thumbPrint, cacheService, logger);
                else
                    certificate = new X509Certificate2(cachedCertificate, "1qazZAQ!");
                return certificate;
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
