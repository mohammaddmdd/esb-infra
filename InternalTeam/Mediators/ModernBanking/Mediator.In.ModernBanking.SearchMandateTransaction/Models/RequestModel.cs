using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.SearchMandateTransaction.Models
{
    public interface IRequestBody { }

    public class RequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MandateUniqueNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string UniqueNumber { get; set; }

        public string BillId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:MM:SS)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:MM:SS)")]
        public string ToDate { get; set; }
        public string NationalCode { get; set; }
        public string CustomerNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CampaignUniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string OrganizationUniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Amount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TransactionStatus { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PageNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PageSize { get; set; }

        public string SourceDepositNumber { get; set; }
        public string DestDepositNumber { get; set; }
        public string MobileNumber { get; set; }
    }

    public class TransactionDateRangeInputModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string dateTimeFrom { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string dateTimeTo { get; set; }
    }
}