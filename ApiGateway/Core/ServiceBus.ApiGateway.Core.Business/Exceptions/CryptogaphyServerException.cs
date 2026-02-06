using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class CryptogaphyServerException : ServerException
    {
        public CryptogaphyServerException(string errorCode, string logMessage, string userMessage, string userMessageName, HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError, params object[] data) :
            base(new ExceptionMessage("SBS_Cryptography_" + errorCode, logMessage, userMessage, userMessageName), httpStatusCode, data)
        {

        }

        public static CryptogaphyServerException ResponseSignPrivateKeyNotExists(int subscriptionId, int moduleId) =>
            new CryptogaphyServerException("1", $"Response Sign Private Key Not Exists for SubscriptionId: {subscriptionId}, ModuleId: {moduleId} ",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static CryptogaphyServerException EncryptionPrivateKeyNotExists(int clientId) =>
            new CryptogaphyServerException("2", $"Encryption Private Key Not Exists for ClientId: {clientId}",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static CryptogaphyServerException EncryptionPublicKeyNotExists(int clientId) =>
            new CryptogaphyServerException("3", $"Encryption Public Key Not Exists for ClientId: {clientId}",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static CryptogaphyServerException DecryptionError(string errorMessage) =>
            new CryptogaphyServerException("4", $"Decryption failed with message: {errorMessage}",
                ErrorMessages.DecryptionError, "DecryptionError");

        public static CryptogaphyServerException HMACError() =>
           new CryptogaphyServerException("5", $"HMAC for decryption does not match encrypted packet.",
               ErrorMessages.DecryptionError, "DecryptionError");
    }
}
