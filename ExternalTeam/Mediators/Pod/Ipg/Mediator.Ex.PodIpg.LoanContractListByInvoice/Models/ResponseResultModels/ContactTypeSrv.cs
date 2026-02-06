using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class ContactTypeSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("ownerId")]
        public long? OwnerId { get; set; }
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }
        [JsonProperty("userId")]
        public long? UserId { get; set; }
        [JsonProperty("access")]
        public string Access { get; set; }
        [JsonProperty("cancelable")]
        public bool? Cancelable { get; set; }
        [JsonProperty("scopes")]
        public List<string> Scopes { get; set; }
    }
}