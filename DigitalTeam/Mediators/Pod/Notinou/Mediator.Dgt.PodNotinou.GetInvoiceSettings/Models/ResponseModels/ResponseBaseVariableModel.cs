using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseBaseVariable
    {
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("eventId")]
        public long? EventId { get; set; }

        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("operators")]
        public List<ResponseOperator> Operators { get; set; }

        [JsonProperty("regex")]
        public string Regex { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("systemDefined")]
        public bool? SystemDefined { get; set; }

        [JsonProperty("typeId")]
        public long? TypeId { get; set; }

        [JsonProperty("typeName")]
        public string TypeName { get; set; }

        [JsonProperty("typePersianName")]
        public string TypePersianName { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
