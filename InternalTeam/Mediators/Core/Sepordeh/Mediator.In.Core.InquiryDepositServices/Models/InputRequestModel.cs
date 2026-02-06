using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryDepositServices.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionCode { get; set; }
        public string TransactionId { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ServiceName { get; set; }
        public string AsyncTrackerId { get; set; }
        public string TransferMoneyBill { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string TransferMoneyBillDate { get; set; }

    }
}