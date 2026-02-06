using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.In.Core.SearchPayaDetails.Models
{
    public interface IRequestBody { }
    public class InputRequestModel:IRequestBody
    {
        public string SourceDepositNumberOrIban { get; set; }

        public string TransactionNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string FromTransactionDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToTransactionDate { get; set; }

        public string Status { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FromAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ToAmount { get; set; }

        public string DestinationIban { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstResult { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MaxResult { get; set; }

        public string FileUniqueIdentifier { get; set; }

        public string ReceiverFirstName { get; set; }

        public string ReceiverLastName { get; set; }

        public string RecieverFullName { get; set; }

        public string BranchCode { get; set; }

        public string BankerId { get; set; }

        public string Bank { get; set; }

        public string AsyncTrackerId { get; set; }

        public string TransactionId { get; set; }

        public string TransferMoneyBillNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm)")]
        public string FromTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm)")]
        public string ToTime { get; set; }
        public string TransactionCode { get; set; }
        public bool? InquirayPayaWithTransactionId { get; set; }
    }
}