namespace ServiceBus.ApiGateway.Core.Infra.Cryptography
{
    public interface IRsaCryptography
    {
        byte[] Decrypt(byte[] dataToDecrypt, string privateKey);

        byte[] Encrypt(byte[] dataToEncrypt, string publicKey);
    }
    public interface IHarimRsaCryptography : IRsaCryptography
    {
    }
}