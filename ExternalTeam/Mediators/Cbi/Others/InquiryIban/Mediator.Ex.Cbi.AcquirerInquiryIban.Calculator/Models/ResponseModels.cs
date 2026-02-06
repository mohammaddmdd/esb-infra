using Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResponseResultData ResultData { get; set; }
    }
}
