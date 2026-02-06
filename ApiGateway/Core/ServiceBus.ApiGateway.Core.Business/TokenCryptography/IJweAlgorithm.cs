namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public interface IJweAlgorithm
    {
        byte[][] Encrypt(byte[] aad, byte[] plainText, byte[] cek);
        byte[] Decrypt(byte[] aad, byte[] cek, byte[] iv, byte[] cipherText, byte[] authTag);
        int KeySize { get; }
    }

}
