using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Xml.Serialization;

namespace Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Models
{
    public partial class ResponseModelGroupPaymenAccountInfoInquiry
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("RsCode")]
        public long RsCode { get; set; }

        [JsonProperty("ResultData")]
        public ResultDataModel ResultData { get; set; }

        [JsonProperty("ErrorList")] 
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class ResultDataModel
    {
        public string AccountNumber { get; set; }
        public string OwnerType { get; set; }
        public string DepositNumber { get; set; }
    }
}