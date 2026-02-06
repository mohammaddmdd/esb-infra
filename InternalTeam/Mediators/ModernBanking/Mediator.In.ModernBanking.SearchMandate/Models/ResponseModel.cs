
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.ModernBanking.SearchMandate.Models
{

    public class ResponseModel
    {
        [JsonProperty("campaignUniqueNumber")]
        public string CampaignUniqueNumber { get; set; }

        [JsonProperty("campaignName")]
        public string CampaignName { get; set; }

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

        [JsonProperty("customerIdentificationNumber")]
        public string CustomerIdentificationNumber { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("customerName")]
        public string CustomerName { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("clientRequestId")]
        public string ClientRequestId { get; set; }

        [JsonProperty("createDate")]
        public string CreateDate { get; set; }

        [JsonProperty("recordStatus")]
        public string RecordStatus { get; set; }

        [JsonProperty("recordVersion")]
        public string RecordVersion { get; set; }

        [JsonProperty("campaignExpireDate")]
        public string CampaignExpireDate { get; set; }

        [JsonProperty("campaignLimitations")]
        public List<campaignLimitation> CampaignLimitations { get; set; }

    }

    public class campaignLimitation
    {
        [JsonProperty("value")]
        public double Value { get; set; }
       
        [JsonProperty("actionType")]
        public string ActionType { get; set; }
       
        [JsonProperty("periodType")]
        public string PeriodType { get; set; }
      
        [JsonProperty("valueType")]
        public string ValueType { get; set; }

    }

    public class ErrorResponseModel
    {

       [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }

       [JsonProperty("errors")]
        public Errors Errors { get; set; }

    }

    public class Errors
    {
        public string[] UniqueNumber { get; set; }
        public string[] RecordStatus { get; set; }
        public string[] CampaignUniqueNumber { get; set; }
        public string[] OrganizationRelationUniqueNumber { get; set; }
        public string[] ParentOrganizationUniqueNumber { get; set; }
        public string[] ChildOrganizationUniqueNumber { get; set; }
        public string[] NationalCode { get; set; }
        public string[] CustomerNumber { get; set; }
        public string[] DepositNumber { get; set; }
        public string[] ClientRequestId { get; set; }
        public string[] FromDate { get; set; }
        public string[] ToDate { get; set; }
        public string[] PageNumber { get; set; }
        public string[] PageSize { get; set; }
    }

}
