using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Text;

namespace Mediator.Pol.CbiPayment.Helpers
{
    public class SignHelper
    {
        public async Task<string> CreateSign(ILogger logger,string data, string polPrivate)
        {
            try
            {               
                byte[] signData;

                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(polPrivate);
                    signData = rsa.SignData(ToHashByte(data), CryptoConfig.MapNameToOID("SHA256"));
                }               
                return Convert.ToBase64String(signData);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw ServiceBusClientException.SignOprationFailed(ex.Message);
            }
        }

        private async Task<X509Certificate2> GetCertificate(IBackendCacheService cacheService, ILogger logger, string certificateFingerPrint)
        {
            try
            {
                var cachedCertificate = await cacheService.GetKey<byte[]>($"Certificates:Pol:{certificateFingerPrint}");
                X509Certificate2 certificate;
                if (cachedCertificate == null)
                {

                    var certCollectionStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
                    certCollectionStore.Open(OpenFlags.ReadOnly);
                    var collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                    if (collection.Count == 0)
                    {
                        certCollectionStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                        certCollectionStore.Open(OpenFlags.ReadOnly);
                        certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                        collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                    }

                    if (collection.Count == 0)
                        throw new Exception($"Specified certificate not found : {certificateFingerPrint}");

                    certificate = collection[0];
                    certCollectionStore.Close();
                    var cert = certificate.Export(X509ContentType.Pfx, "1qazZAQ!");
                    await cacheService.SetAsync($"Certificates:Pol:{certificateFingerPrint}", cert, null);
                }
                else
                    certificate = new X509Certificate2(cachedCertificate, "1qazZAQ!");

                return certificate;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ErrorGetCertificateFingerPrint-{ex.Message}");
                throw;
            }
        }

        private static byte[] ToHashByte(string text)
        {
            byte[] hash;
            using (var sha1Hasher = new SHA1Managed())
            {
                var encoding = new UTF8Encoding();
                var data = encoding.GetBytes(text);
                hash = sha1Hasher.ComputeHash(data);
            }
            return hash;
        }
    }
}
