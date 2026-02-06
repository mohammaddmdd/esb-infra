namespace ServiceBus.ApiGateway.Core.Infra.Cryptography
{
    public interface IAesCryptography
    {
        byte[] Encrypt(byte[] dataToEncrypt, byte[] key, byte[] iv);
        byte[] Decrypt(byte[] dataToDecrypt, byte[] key, byte[] iv);
    }

    public interface IHarimAesCryptography : IAesCryptography
    {
    }
}