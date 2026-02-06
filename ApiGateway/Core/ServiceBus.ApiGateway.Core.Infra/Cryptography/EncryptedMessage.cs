namespace ServiceBus.ApiGateway.Core.Infra.Cryptography
{
    public class EncryptedMessage
    {
        public byte[] EncryptedData;
        public byte[] EncryptedAesKey;
        public byte[] AesIv;
    }

    public class EncOtpRequestData
    {
        public string encryptedKey { get; set; }
        public string encryptedData { get; set; }
        public string iv { get; set; }
    }
}