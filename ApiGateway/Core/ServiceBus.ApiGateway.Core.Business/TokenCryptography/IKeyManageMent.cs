namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public interface IKeyManageMent
    {
        byte[] UnWrap(byte[] encryptedCek, object key, int cekSizeBits);
    }

}
