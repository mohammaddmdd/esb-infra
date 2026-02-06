using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels
{
    public class Data
    {
        [JsonProperty("referenceNumber")] 
        public string ReferenceNumber { get; set; }

        [JsonProperty("detail")]
        public List<DetailResponse> Detail { get; set; }
    }
}
