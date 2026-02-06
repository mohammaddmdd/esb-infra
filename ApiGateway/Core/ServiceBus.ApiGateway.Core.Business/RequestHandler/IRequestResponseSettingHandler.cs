using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System.Threading.Tasks;


namespace ServiceBus.ApiGateway.Core.Business.RequestHandler
{
    public interface IRequestResponseSettingHandler
    {

        Task<byte[]> DecryptRequestAsync(IHeaderDictionary headerDictionary, byte[] requestBodyBytes, string reqPrivateKey , LogState? logState);

        Task<ResponseMessage> Encrypt(ResponseMessage responseMessage, ClientModel clientModel);

        ResponseMessage Sign(ResponseMessage responseMessage, string responseSignPrivateKey);
    }
}
