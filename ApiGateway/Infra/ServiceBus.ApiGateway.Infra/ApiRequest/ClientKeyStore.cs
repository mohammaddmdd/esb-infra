using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.IO;

namespace ServiceBus.ApiGateway.Infra.ApiRequest
{
    public class ClientKeyStore : IClientKeyStore
    {
        public ClientKeyStore()
        {
        }

        public string GetClientPrivatKey(string apiKey)
        {
            //string path = $"{Path.Combine(SystemSettings.RequestManagerOptions.EncryptionPrivateKeyFileUriPrefix, apiKey)}.txt";

            //if (File.Exists(path))
            //{
            //    return File.ReadAllText(path);
            //}

            return SystemSettings.PrivateKey;
        }
    }
}