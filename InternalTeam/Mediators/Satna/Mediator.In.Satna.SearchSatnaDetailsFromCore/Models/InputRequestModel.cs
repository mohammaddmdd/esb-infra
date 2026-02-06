using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Satna.SearchSatnaDetailsFromCore.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public int? FirstResult { get; set; }
        public int? MaxResult { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string RequestFromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string RequestToDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FromAmount { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ToAmount { get; set; }
        public string TransactionNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string BranchCode { get; set; }
        public string Status { get; set; }
        public string TypeId { get; set; }
        public string ReferenceNumber { get; set; }
        public string DestinationIban { get; set; }
        public string ReceiverFirstName { get; set; }
        public string ReceiverLastName { get; set; }
        public string SourceDepositNumberOrIban { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm)")]
        public string RequestFromTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm)")]
        public string RequestToTime { get; set; }

    }
}

