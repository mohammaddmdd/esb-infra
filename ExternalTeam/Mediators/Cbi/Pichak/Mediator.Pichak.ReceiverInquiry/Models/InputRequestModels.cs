using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Pichak.ReceiverInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Receiver> ReceiversId { get; set; }

        internal async Task ValidateRequestAsync(IRequestManager requestManager, int maxReceiverInquiryItems)
        {

            if (ReceiversId.Count == 0)
            {
                var message = await requestManager.GetResultMessageByRsCode(3020);
                throw new MediatorException($"ListMemberLessThanAllowed {ReceiversId.Count}", message.RsCode, new List<ErrorItem> { new ErrorItem { Code = message.RsCode, Desc = message.FaMessage, ParamName = "ReceiversId", ParamPath = "ReceiversId" } });
            }

            if (ReceiversId.Count > maxReceiverInquiryItems)
            {
                var message = await requestManager.GetResultMessageByRsCode(2954);
                throw new MediatorException($"ListMemberMoreThanAllowed {ReceiversId.Count}", message.RsCode, new List<ErrorItem> { new ErrorItem { Code = message.RsCode, Desc = message.FaMessage, ParamName = "ReceiversId", ParamPath = "ReceiversId" } });
            }
        }
    }

    public class Receiver
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int IdType { get; set; }

    }
}
