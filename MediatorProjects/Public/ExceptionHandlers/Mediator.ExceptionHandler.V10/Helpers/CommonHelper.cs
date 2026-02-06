using Mediator.ExceptionHandler.V10.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Mediator.ExceptionHandler.V10.Helpers
{
    public static class CommonHelper
    {
        public static string CreateEncryptedData(byte[] dataToSignAndEncrypt, X509Certificate2 signingCert, string privateKey, byte[] key, byte[] iv, ILogger logger)
        {
            var (cms, result) = Encode(dataToSignAndEncrypt, signingCert, privateKey, logger);
            if (!string.IsNullOrWhiteSpace(result))
                return result;

            var (cipher, cipherResult) = Encrypt(cms, key, iv, logger);
            if (!string.IsNullOrWhiteSpace(cipherResult))
                return cipherResult;

            return Convert.ToBase64String(cipher);
        }

        public static async Task<(X509Certificate2 cert, string result)> LoadCertificate(string certificateFingerPrint, string certificateName, IBackendCacheService cacheService, ILogger logger)
        {
            string result = null;
            try
            {
                var cachedCertificate = await cacheService.GetKey<byte[]>($"Certificates:{certificateName}:{certificateFingerPrint}");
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
                    await cacheService.SetAsync($"Certificates:{certificateName}:{certificateFingerPrint}", cert, null);
                }
                else
                    certificate = new X509Certificate2(cachedCertificate, "1qazZAQ!");

                return (certificate, result);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                result = AhkamError.Set(93, "کلید معتبر نمیباشد").ToJson();
                return (null, result);
            }
        }

        #region PrivateMethods

        private static (byte[] cms, string result) Encode(byte[] dataToSign, X509Certificate2 signingCert, string keyXml, ILogger logger)
        {
            try
            {
                CmsSigner signer;
                ContentInfo contentInfo = new ContentInfo(dataToSign);
                SignedCms signedCms = new SignedCms(contentInfo, false);

                if (signingCert.HasPrivateKey)
                {
                    signer = new CmsSigner(signingCert);
                    signedCms.ComputeSignature(signer);
                }
                else
                {
                    RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
                    rsa.FromXmlString(keyXml);
                    using X509Certificate2 certWithKey = signingCert.CopyWithPrivateKey(rsa);
                    signer = new CmsSigner(certWithKey);
                    signedCms.ComputeSignature(signer);
                }


                byte[] myCmsMessage = signedCms.Encode();

                // The signed CMS/PKCS #7 message is ready to send.
                // The original content is included in this byte array.

                return (myCmsMessage, null);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var result = AhkamError.Set(94, "امضا معتبر نمیباشد").ToJson();
                return (null, result);
            }
        }

        private static (byte[] cipher, string result) Encrypt(byte[] dataToEncrypt, byte[] key, byte[] iv, ILogger logger)
        {
            try
            {
                using AesCryptoServiceProvider aes = new AesCryptoServiceProvider { Key = key, IV = iv, Padding = PaddingMode.PKCS7, Mode = CipherMode.CBC };
                using MemoryStream memoryStream = new MemoryStream();
                using CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
                cryptoStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
                cryptoStream.FlushFinalBlock();
                return (memoryStream.ToArray(), null);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var result = AhkamError.Set(0, "خطا در رمزنگاری").ToJson();
                return (null, result);
            }
        }

        public static (X509Certificate2 cert, string result) GetCertificate(ILogger logger)
        {
            string result = null;
            try
            {
                var siaghPfx = SystemSettings.RequestManagerOptions.MediatorOptions["SiaghPfx"];
                var pichakCertPass = SystemSettings.RequestManagerOptions.MediatorOptions["SiaghCertPass"];

                byte[] rawPfx = Convert.FromBase64String(siaghPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    pichakCertPass,
                    X509KeyStorageFlags.Exportable                    
                );                
                
                return (certificate, result);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                result = AhkamError.Set(93, "کلید معتبر نمیباشد").ToJson();
                return (null, result);
            }
        }        

        #endregion
    }
}
