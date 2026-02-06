using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.MessageQueue
{
    public interface IDispatcher
    {
        Task<ResponseMessage> SendRequestToEndpointAsync(DispatcherMessage dispatcherMessage);
        Task AddTrxListToQueue(DispatcherMessage dispatcherMessage);
        Task RecordApiStepData(string requestId, List<(string, string)> moduleApiStepsData, JsonSerializerSettings jsonSerializerSettings, string dataBaseName);
    }
}
