namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IEncryptionUtil
    {
        string AesDecrypt(string data, string key);
        string AesEncrypt(string data, string key);
    }
}
