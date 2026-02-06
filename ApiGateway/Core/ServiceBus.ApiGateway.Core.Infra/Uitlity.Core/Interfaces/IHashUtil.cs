namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IHashUtil
    {
        string GetSHA256Hash(string input);
    }
}