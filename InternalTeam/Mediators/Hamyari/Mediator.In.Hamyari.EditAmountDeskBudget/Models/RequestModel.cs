using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Serialization;

namespace Mediator.In.Hamyari.EditAmountDeskBudget.Models
{
    public class RequestModel
    {
        private string description;
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ExpireDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;DateTime(HH:mm:ss)")]
        public string ExpireTime { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description
        {
            get => description;
            set => description = !string.IsNullOrEmpty(value) ? value : null;
        }
        [JsonProperty(Required = Required.Always)]
        public int DeskBudgetId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int RowVersion { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BankerCode { get; set; }
    }
}
