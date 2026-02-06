using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Barat.BankTransferCode.Shared;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.Ex.Barat.BankTransferCode.Helpers
{
    public class EncryptionHelper
    {
        public static string EncryptData(string dataToEncrypt, string publicKey, ILogger logger)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(dataToEncrypt) || string.IsNullOrWhiteSpace(publicKey))
                    throw new MediatorException("Data to encrypt or PublicKey  cannot be null or empty", (int)RsCodeType.UnknownError);

                var aesKey = CreateRandomKeyByteArray(16);
                var iv = CreateRandomKeyByteArray(16);

                byte[] cipherText;
                using (var aes = Aes.Create())
                {
                    aes.Key = aesKey;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    using (var encryptor = aes.CreateEncryptor())
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(dataToEncrypt);
                        cipherText = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                    }
                }

                byte[] authTag;
                using (var hmac = new HMACSHA256(aesKey))
                {
                    authTag = hmac.ComputeHash(cipherText);
                };

                byte[] encryptedKey;
                using (RSA rsa = RSA.Create())
                {
                    ImportPemPublicKey(rsa, publicKey);
                    encryptedKey = rsa.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);
                }

                string header = Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"alg\":\"RSA-OAEP-256\",\"enc\":\"A128CBC-HS256\"}"));
                string encryptedKeyBase64 = Convert.ToBase64String(encryptedKey);
                string cipherTextBase64 = Convert.ToBase64String(cipherText);
                string authTagBase64 = Convert.ToBase64String(authTag);
                string ivBase64 = Convert.ToBase64String(iv);

                return $"{header}.{encryptedKeyBase64}.{ivBase64}.{cipherTextBase64}.{authTagBase64}";
                
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error occurred during encryption", (int)RsCodeType.UnknownError);
            }
        }


        public static string DecryptData(string encryptedData, string privateKey, ILogger logger)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(encryptedData) || string.IsNullOrWhiteSpace(privateKey))
                    throw new MediatorException("Data to encrypt or PublicKey  cannot be null or empty", (int)RsCodeType.UnknownError);

                string[] parts = encryptedData.Split('.');
                if (parts.Length != 5)
                    throw new ArgumentException("Invalid JWE format.");

                string header = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0]));
                byte[] encryptedKey = Convert.FromBase64String(parts[1]);
                byte[] iv = Convert.FromBase64String(parts[2]);
                byte[] cipherText = Convert.FromBase64String(parts[3]);
                byte[] authTag = Convert.FromBase64String(parts[4]);

                byte[] aesKey;
                using (RSA rsa = RSA.Create())
                {
                    ImportPemPrivateKey(rsa, privateKey);
                    aesKey = rsa.Decrypt(encryptedKey, RSAEncryptionPadding.OaepSHA256);
                }

                using (var hmac = new HMACSHA256(aesKey))
                {
                    byte[] computedAuthTag = hmac.ComputeHash(cipherText);
                    if (!CompareByteArrays(authTag, computedAuthTag))
                        throw new CryptographicException("Authentication failed. The data has been tampered with.");
                }
                string plainText;
                using (var aes = Aes.Create())
                {
                    aes.Key = aesKey;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (var decryptor = aes.CreateDecryptor())
                    {
                        byte[] plainBytes = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                        plainText = Encoding.UTF8.GetString(plainBytes);
                    }
                }

                return plainText;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Error occurred during decryption", (int)RsCodeType.UnknownError);
            }

        }



        #region PrivateMethods
        private static bool CompareByteArrays(byte[] array1, byte[] array2)
        {
            if (array1.Length != array2.Length)
                return false;

            for (int i = 0; i < array1.Length; i++)
                if (array1[i] != array2[i])
                    return false;

            return true;
        }

        public static RSA ImportPemPublicKey(RSA rsa, string publicKeyPem)
        {
            if (publicKeyPem.StartsWith("-----BEGIN PUBLIC KEY-----"))
            {
                publicKeyPem = publicKeyPem.Replace("-----BEGIN PUBLIC KEY-----", "")
                                                 .Replace("-----END PUBLIC KEY-----", "")
                                                 .Replace("\n", "")
                                                 .Replace("\r", "");
            }
            
            byte[] publicKeyBytes = Convert.FromBase64String(publicKeyPem);
            rsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);
            return rsa;
        }

        public static RSA ImportPemPrivateKey(RSA rsa, string privateKeyPem)
        {
            if (privateKeyPem.StartsWith("-----BEGIN RSA PRIVATE KEY-----"))
            {
                privateKeyPem = privateKeyPem.Replace("-----BEGIN RSA PRIVATE KEY-----", "")
                                                 .Replace("-----END RSA PRIVATE KEY-----", "")
                                                 .Replace("\n", "")
                                                 .Replace("\r", "")
                                                 .Trim();
            }

            byte[] privateKeyBytes = Convert.FromBase64String(privateKeyPem);
            rsa.ImportRSAPrivateKey(privateKeyBytes, out _);
            return rsa;
        }

        private static byte[] CreateRandomKeyByteArray(int length)
        {
            using var randomNumberGenerator = new RNGCryptoServiceProvider();
            var randomNumber = new byte[length];
            randomNumberGenerator.GetBytes(randomNumber);
            return randomNumber;
        }

        #endregion

    }


}
