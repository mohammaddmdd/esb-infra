using Jose;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Helpers
{
    public class AuthorizationHelper
    {
        public static async Task<X509Certificate2> GetCertificate(IBackendCacheService cacheService, string certificateFingerPrint, ILogger logger)
        {
            try
            {
                var cachedCertificate = await cacheService.GetKey<byte[]>(certificateFingerPrint);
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
                    var cert = certificate.Export(X509ContentType.Pfx, "123");
                    await cacheService.SetAsync(certificateFingerPrint, cert, null);
                }
                else
                    certificate = new X509Certificate2(cachedCertificate, "123");

                return certificate;
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                throw new MediatorException("GetCertificateExc", 0);
            }
        }
       
        public static string Sign(string payload, X509Certificate2 certificate, ILogger logger, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var certificateString = Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None);

                if (extraHeaders == null)
                    extraHeaders = new Dictionary<string, object>();

                if (addCertificateHeader)
                    extraHeaders.Add("x5c", new[] { certificateString });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };

                return JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("SignExc", 0);
            }
        }
        
        public static bool Verify(string token, X509Certificate2 certificate, ILogger logger, string plainbody, bool detached)
        {
            try
            {
                token = FixToken(token, detached, plainbody, logger);
                string[] tokenParts = token.SplitString(".");

                var isValid = false;
                using var sha256 = SHA256.Create();
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes($@"{tokenParts[0]}.{tokenParts[1]}"));

                var rsaDeformatter = new RSAPKCS1SignatureDeformatter(certificate.GetRSAPrivateKey());
                rsaDeformatter.SetHashAlgorithm("SHA256");
                isValid = rsaDeformatter.VerifySignature(hash, FromBase64Url(tokenParts[2]));

                return isValid;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("VerifyExc", 0);
            }
        }
        
        public static string Decode(string token, X509Certificate2 certificate, ILogger logger, string plainbody, bool detached)
        {
            try
            {
                token = FixToken(token, detached, plainbody, logger);
                var decoded = JWT.Decode(token, certificate.GetRSAPrivateKey(), alg: JweAlgorithm.RSA_OAEP_256, enc: JweEncryption.A128CBC_HS256);
                return decoded;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("DecodeExc", 0);
            }
        }
       
        public static string Encrypt(string plainText, X509Certificate2 certificate, ILogger logger)
        {
            try
            {
                var recipient = new[] { new JweRecipient(JweAlgorithm.RSA_OAEP_256, certificate.PublicKey.Key, null) };
                var token = JWE.Encrypt(plainText, recipient, JweEncryption.A128CBC_HS256);
                return token;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("EncryptExc", 0);
            }
        }
       
        public static string Decrypt(string encryptedText, X509Certificate2 certificate, ILogger logger)
        {
            try
            {
                JweToken token = JWE.Decrypt(encryptedText, certificate.PrivateKey, JweAlgorithm.RSA_OAEP_256, JweEncryption.A128CBC_HS256);
                return token.Plaintext;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("DecryptExc", 0);
            }

        }

        #region Privates
       
        private static string FixToken(string token, bool detached, string plainBody, ILogger logger)
        {
            try
            {
                var firstDot = token.IndexOf(".");
                var lastDot = token.LastIndexOf(".");
                var bodyEncoded = Base64UrlEncoder.Encode(plainBody);
                return detached ? $"{token.Substring(0, firstDot + 1)}{bodyEncoded}{token.Substring(lastDot)}" : token;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInToken", 0);
            }
        }
      
        private static byte[] FromBase64Url(string base64Url)
        {
            string padded = base64Url.Length % 4 == 0
                ? base64Url : base64Url + "====".Substring(base64Url.Length % 4);
            string base64 = padded.Replace("_", "/")
                                  .Replace("-", "+");
            return Convert.FromBase64String(base64);
        }

        #endregion
    }
}
