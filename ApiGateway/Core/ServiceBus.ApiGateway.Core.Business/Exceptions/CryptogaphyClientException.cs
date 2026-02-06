using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class CryptogaphyClientException : ClientException
    {
        public CryptogaphyClientException(string errorCode, string logMessage, string userMessage, string userMessageName, HttpStatusCode statusCode = HttpStatusCode.BadRequest, params object[] data) :
            base(new ExceptionMessage("SBC_Cryptography_" + errorCode, logMessage, userMessage, userMessageName), statusCode, data)
        {

        }

        public static CryptogaphyClientException EncryptionKeyMissing =>
            new CryptogaphyClientException("1", "EncryptionKeyMissing", ErrorMessages.EncryptionKeyMissing, "EncryptionKeyMissing");

        public static CryptogaphyClientException EncryptionIVMissing =>
            new CryptogaphyClientException("2", "EncryptionIVMissing", ErrorMessages.EncryptionIVMissing, "EncryptionIVMissing");

        public static CryptogaphyClientException InvalidEncryptionKey =>
            new CryptogaphyClientException("3", "InvalidEncryptionKey", ErrorMessages.InvalidEncryptionKey, "InvalidEncryptionKey");

        public static CryptogaphyClientException InvalidEncryptionIV =>
            new CryptogaphyClientException("4", "InvalidEncryptionIV", ErrorMessages.InvalidEncryptionIV, "InvalidEncryptionIV");

        public static CryptogaphyClientException InvalidEncryptedBody =>
            new CryptogaphyClientException("5", "InvalidEncryptedBody", ErrorMessages.InvalidEncryptedBody, "InvalidEncryptedBody");
    }
}