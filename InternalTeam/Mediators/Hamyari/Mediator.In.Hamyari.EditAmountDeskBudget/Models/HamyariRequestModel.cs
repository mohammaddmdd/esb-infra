using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Mediator.In.Hamyari.EditAmountDeskBudget.Models
{
    public class HamyariRequestModel
    {
        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }
        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }
        private string description;
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description
        {
            get => description;
            set => description = string.IsNullOrEmpty(value) ? null : value;
        }
        [JsonProperty("id")]
        public int DeskBudgetId { get; set; }
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
        [JsonProperty("rowVersion")]
        public int RowVersion { get; set; }
    }
}
