using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Models.SubModels;

namespace Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
    }   
}
