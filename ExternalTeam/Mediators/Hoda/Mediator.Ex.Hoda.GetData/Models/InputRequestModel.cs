using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Hoda.GetData.Shared;
using System.Collections.Generic;

namespace Mediator.Ex.Hoda.GetData.Models
{
    public class InputRequest
    {
        [Description("توکن احراز هویت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AuthAssertion { get; set; }

        [Description("شماره مرجع تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RefID { get; set; }

        [Description("شناسه درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SpReqId { get; set; }

        internal async Task Validate(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(SpReqId, dispatcherMessage.Client);

            if (!success)
                throw new MediatorException("Invalid SpReqId", 1038, new List<ErrorItem>() { new ErrorItemWithValue { Code = rsCode, ParamName = "SpReqId", ParamPath = "SpReqId", Values = new List<object> { SpReqId } } });
        }
    }
}
