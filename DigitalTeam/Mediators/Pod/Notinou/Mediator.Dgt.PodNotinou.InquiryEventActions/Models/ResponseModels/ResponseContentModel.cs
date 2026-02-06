using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResponseContent
    {
        [JsonProperty("actionName")]
        public string ActionName { get; set; }

        [JsonProperty("actionType")]
        public string ActionType { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("template")]
        public string Template { get; set; }

        [JsonProperty("templateId")]
        public long? TemplateId { get; set; }

        [JsonProperty("customizable")]
        public bool? Customizable { get; set; }

        [JsonProperty("maskPattern")]
        public string MaskPattern { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("owner")]
        public long? Owner { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("configDetails")]
        public List<ResponseConfigDetail> ConfigDetails { get; set; }

        [JsonProperty("pushMetadata")]
        public ResponsePushMetadata PushMetadata { get; set; }

        [JsonProperty("smsMetadata")]
        public ResponseSmsMetadata SmsMetadata { get; set; }

        [JsonProperty("emailMetadata")]
        public ResponseEmailMetadata EmailMetadata { get; set; }

        [JsonProperty("extraTemplateInfo")]
        public List<ResponseExtraTemplate> ExtraTemplateInfo { get; set; }
    }
}
