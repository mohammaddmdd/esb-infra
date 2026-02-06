using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.SearchMandate.Models
{
   public class RequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string UniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RecordStatus { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CampaignUniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string OrganizationRelationUniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ParentOrganizationUniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ChildOrganizationUniqueNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        public string DepositNumber { get; set; }

        public string ClientRequestId { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PageNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PageSize { get; set; }
    }

    public class CreateDateRangeInputModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string dateTimeFrom { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string dateTimeTo { get; set; }
    }
}
