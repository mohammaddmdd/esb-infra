using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.Cryptography
{
    public interface ICryptographyService
    {
        Task<EncryptedMessage> EncryptData(byte[] original, string rsaPublicKey);
        Task<byte[]> DecryptData(EncryptedMessage message, string rsaPrivateKey);
        byte[] EncodeMessage(string content, CryptographyAlgorithmType? algorithm, Dictionary<string, object> encParams = null);
        string DecodeMessage(byte[] message, CryptographyAlgorithmType? algorithm, Dictionary<string, object> encParams = null);
    }

    public interface IHarimCryptographyService : ICryptographyService
    {
    }
}