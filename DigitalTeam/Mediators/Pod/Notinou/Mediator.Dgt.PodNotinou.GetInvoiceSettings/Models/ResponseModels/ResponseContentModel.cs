using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseContent
    {
        [JsonProperty("announcement")]
        public bool? Announcement { get; set; }

        [JsonProperty("automaticIssueVariableStateSrv")]
        public ResponseAutomaticIssueVariableStateSrv AutomaticIssueVariableStateSrv { get; set; }

        [JsonProperty("depositCode")]
        public string DepositCode { get; set; }

        [JsonProperty("depositName")]
        public string DepositName { get; set; }

        [JsonProperty("dueDate")]
        public long? DueDate { get; set; }

        [JsonProperty("eventId")]
        public long? EventId { get; set; }

        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("issueAutomatic")]
        public ResponseIssueAutomatic IssueAutomatic { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("otherEventsDescription")]
        public string OtherEventsDescription { get; set; }

        [JsonProperty("otherEventsName")]
        public string OtherEventsName { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        //[JsonProperty("products")]
        //public List<ResponseProduct> Products { get; set; }

        [JsonProperty("hasProduct")]
        public bool? HasProduct { get; set; }

        [JsonProperty("redirectUri")]
        public ResponseRedirectUri RedirectUri { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
