using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;

namespace ServiceBus.ApiGateway.Infra.Cryptography
{
    public class CryptographyService : ICryptographyService
    {
        private readonly IAesCryptography _aesCryptography;
        private readonly IRsaCryptography _rsaCryptography;
        private readonly ISwitchTripleDesCryptography _switchTripleDesCryptography;
        private readonly ITripleDesCryptography _tripleDesCryptography;
        private readonly ILogger _logger;
        private IAesCryptography aesCryptography;
        private IRsaCryptography rsaCryptography;

        public CryptographyService(IAesCryptography aesCryptography, IRsaCryptography rsaCryptography, ITripleDesCryptography tripleDesCryptography,
            ILogger<CryptographyService> logger,
            ISwitchTripleDesCryptography switchTripleDesCryptography)
        {
            this._aesCryptography = aesCryptography;
            this._rsaCryptography = rsaCryptography;
            _tripleDesCryptography = tripleDesCryptography;
            _switchTripleDesCryptography = switchTripleDesCryptography;
            _logger = logger;

        }

        public CryptographyService(IAesCryptography aesCryptography, IRsaCryptography rsaCryptography)
        {
            this.aesCryptography = aesCryptography;
            this.rsaCryptography = rsaCryptography;
        }

        public byte[] EncodeMessage(string content, CryptographyAlgorithmType? algorithm, Dictionary<string, object> encParams = null)
        {

            byte[] key = null;
            byte[] res = null;
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(content);

                if (encParams != null)
                    key = encParams.ContainsKey("key") ? (byte[])encParams["key"] : null;

                switch (algorithm)
                {
                    case CryptographyAlgorithmType.SwitchTripleDes:
                        res = _switchTripleDesCryptography.Encrypt(data);
                        break;
                    case CryptographyAlgorithmType.TripleDes:
                        res = _tripleDesCryptography.Encrypt(data, key);
                        break;
                    default:
                        _logger.LogWarning("CryptographyAlgorithmType is null");
                        return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EncodeMessage error" + ex.Message);
            }

            return res;
        }

        public string DecodeMessage(byte[] message, CryptographyAlgorithmType? algorithm, Dictionary<string, object> encParams = null)
        {
            byte[] key = null;

            string res = string.Empty;
            try
            {
                if (encParams != null)
                    key = encParams.ContainsKey("key") ? (byte[])encParams["key"] : null;

                switch (algorithm)
                {
                    case CryptographyAlgorithmType.SwitchTripleDes:
                        res = _switchTripleDesCryptography.Decrypt(message);
                        break;
                    case CryptographyAlgorithmType.TripleDes:
                        res = _tripleDesCryptography.Decrypt(message, key);
                        break;
                    default:
                        _logger.LogWarning("CryptographyAlgorithmType is null");
                        return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EncodeMessage error" + ex.Message);
            }

            return res;
        }


        public async Task<EncryptedMessage> EncryptData(byte[] original, string rsaPublicKey)
        {
            var aesKey = GenerateRandomNumber(32);
            var encryptedMessage = new EncryptedMessage
            {
                AesIv = GenerateRandomNumber(16)
            };

            // Encrypt data with AES and AES Key with RSA
            encryptedMessage.EncryptedData = _aesCryptography.Encrypt(original, aesKey, encryptedMessage.AesIv);
            encryptedMessage.EncryptedAesKey = _rsaCryptography.Encrypt(aesKey, rsaPublicKey);

            return encryptedMessage;
        }

        public async Task<byte[]> DecryptData(EncryptedMessage message, string rsaPrivateKey)
        {
            try
            {
                var aesKey = _rsaCryptography.Decrypt(message.EncryptedAesKey, rsaPrivateKey);

                return _aesCryptography.Decrypt(message.EncryptedData, aesKey, message.AesIv);
            }
            catch (Exception exception)
            {
                throw CryptogaphyServerException.DecryptionError(exception.Message);
            }
        }

        private static byte[] GenerateRandomNumber(int length)
        {
            using (var randomNumberGenerator = new RNGCryptoServiceProvider())
            {
                var randomNumber = new byte[length];
                randomNumberGenerator.GetBytes(randomNumber);

                return randomNumber;
            }
        }
    }
}