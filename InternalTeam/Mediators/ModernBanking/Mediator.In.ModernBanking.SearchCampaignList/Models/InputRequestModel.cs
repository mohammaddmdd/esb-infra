using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.SearchCampaignList.Models
{
    public class InputRequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string UniqueNumber { get; set; }
        public string Name { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string OrganizationRelationUniqueNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ParentOrganizationUniqueNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ChildOrganizationUniqueNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RecordStatus { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string CreateFromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string CreateToDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string ExpireFromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string ExpireToDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PageNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PageSize { get; set; }

    }

    public class CreateDateRangeInputModel
    {
        public string dateTimeFrom { get; set; }

        public string dateTimeTo { get; set; }
    }

    public class ExpireDateRangeInputModel
    {
        public string dateTimeFrom { get; set; }

        public string dateTimeTo { get; set; }
    }
}
