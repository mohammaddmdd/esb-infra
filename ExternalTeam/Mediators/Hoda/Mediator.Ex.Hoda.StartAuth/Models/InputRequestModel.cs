using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Ex.Hoda.StartAuth.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SpReqId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ServiceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CallBackUrl { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int LoaID { get; set; }

        internal async Task ValidateAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(SpReqId, dispatcherMessage.Client);

            if (!success)
                throw new MediatorException("Invalid SpReqId", 1038, new List<ErrorItem>() { new ErrorItemWithValue { Code = rsCode, ParamName = "SpReqId", ParamPath = "SpReqId", Values = new List<object> { SpReqId } } });
        }
    }
}
