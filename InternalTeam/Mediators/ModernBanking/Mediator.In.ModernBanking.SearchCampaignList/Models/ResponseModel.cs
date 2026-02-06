using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.SearchCampaignList.Models
{
    public class BatchSearchCampaignResponse
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("campaignName")]
        public string CampaignName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("organizationRelationUniqueNumber")]
        public string OrganizationRelationUniqueNumber { get; set; }

        [JsonProperty("parentOrganizationUniqueNumber")]
        public string ParentOrganizationUniqueNumber { get; set; }

        [JsonProperty("childOrganizationUniqueNumber")]
        public string ChildOrganizationUniqueNumber { get; set; }

        [JsonProperty("parentOrganizationName")]
        public string ParentOrganizationName { get; set; }

        [JsonProperty("childOrganizationName")]
        public string ChildOrganizationName { get; set; }

        [JsonProperty("createDate")]
        public string CreateDate { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("recordStatus")]
        public string RecordStatus { get; set; }

        [JsonProperty("recordVersion")]
        public string RecordVersion { get; set; }

        [JsonProperty("limitations")]
        public List<Limitation> Limitations { get; set; }

    }


    public class Limitation
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("actionType")]
        public string ActionType { get; set; }

        [JsonProperty("periodType")]
        public string PeriodType { get; set; }

        [JsonProperty("valueType")]
        public string ValueType { get; set; }
    }
}