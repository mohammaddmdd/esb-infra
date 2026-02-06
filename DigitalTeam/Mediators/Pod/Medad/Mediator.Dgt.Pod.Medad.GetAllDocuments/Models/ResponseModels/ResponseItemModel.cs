using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels
{
    public class ResponseItem
    {
        [JsonProperty("slug")]
        public string Slug { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("customId")]
        public string CustomId { get; set; }

        [JsonProperty("finalOwnerAction")]
        public string FinalOwnerAction { get; set; }

        [JsonProperty("validateAt")]
        public DateTime? ValidateAt { get; set; }

        [JsonProperty("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("owner")]
        public ResponseOwner Owner { get; set; }

        [JsonProperty("templateName")]
        public string TemplateName { get; set; }
    }
}
