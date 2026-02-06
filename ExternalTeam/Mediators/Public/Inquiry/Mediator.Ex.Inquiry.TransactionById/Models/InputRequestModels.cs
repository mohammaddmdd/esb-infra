using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Ex.Inquiry.TransactionById.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        internal async Task ValidateAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(TransactionId, dispatcherMessage.Client);

            if (!success)
                throw new MediatorException("Invalid TransactionId", 1038, new List<ErrorItem>() { new ErrorItem { Code = rsCode, ParamName = "TransactionId", ParamPath = "TransactionId" } });
        }
    }
}
