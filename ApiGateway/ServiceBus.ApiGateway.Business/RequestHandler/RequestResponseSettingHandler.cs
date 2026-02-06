using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public class RequestResponseSettingHandler : IRequestResponseSettingHandler
    {
        private readonly ICryptographyService _cryptographyService;
        private readonly ISignatureUtil _signatureUtil;
        private readonly ILogger _logger;
        public RequestResponseSettingHandler(ICryptographyService cryptographyService, ISignatureUtil signatureUtil, ILogger<RequestResponseSettingHandler> logger)
        {
            _cryptographyService = cryptographyService;
            _signatureUtil = signatureUtil;
            _logger = logger;
        }

        public async Task<byte[]> DecryptRequestAsync(IHeaderDictionary headerDictionary, byte[] requestBodyBytes, string reqPrivateKey, LogState? logState)
        {
            _logger.DecryptRequestBodyStart(logState);

            var base64Key = headerDictionary[Constants.Header.EncryptedAesKey];
            if (string.IsNullOrEmpty(base64Key))
                throw CryptogaphyClientException.EncryptionKeyMissing;

            if (!Base64.TryParse(base64Key, out var key))
                throw CryptogaphyClientException.InvalidEncryptionKey;

            var base64Iv = headerDictionary[Constants.Header.AesIv];
            if (string.IsNullOrEmpty(base64Iv))
                throw CryptogaphyClientException.EncryptionIVMissing;

            if (!Base64.TryParse(base64Iv, out var iv))
                throw CryptogaphyClientException.InvalidEncryptionIV;

            var encryptedMessage = new EncryptedMessage
            {
                EncryptedData = requestBodyBytes,
                EncryptedAesKey = key,
                AesIv = iv
            };

            return await _cryptographyService.DecryptData(encryptedMessage, reqPrivateKey);
        }

        public async Task<ResponseMessage> Encrypt(ResponseMessage responseMessage, ClientModel clientModel)
        {
            _logger?.EncryptContentOfResponseMessageStart();
            if (!string.IsNullOrEmpty(responseMessage.Content))
            {
                var encryptedMessage = await _cryptographyService.EncryptData(responseMessage.Content.ConvertToBytes(), clientModel.CryptographyResponsePublicKey);
                responseMessage.Content = Convert.ToBase64String(encryptedMessage.EncryptedData);
                responseMessage.Headers.Add(Constants.Header.EncryptedAesKey, new string[] { Convert.ToBase64String(encryptedMessage.EncryptedAesKey) });
                responseMessage.Headers.Add(Constants.Header.AesIv, new string[] { Convert.ToBase64String(encryptedMessage.AesIv) });
            }
            else
            {
                throw ServiceBusServerException.ErrorInEncryptionResponseBody();
            }
            return responseMessage;
        }

        public ResponseMessage Sign(ResponseMessage responseMessage, string responseSignPrivateKey)
        {
            _logger?.SignContentOfResponseMessageStart();
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(responseSignPrivateKey);
                var signedValue = _signatureUtil.SignDataBase64($"{responseMessage.Content}", rsa);
                responseMessage.Headers?.Add(Constants.Header.Signature, new string[] { signedValue });
            }

            return responseMessage;
        }
    }
}