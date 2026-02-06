using Test.Unit.Mediators.Cbi.Rate.GetRates.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates.Models
{
    public class ResponseTest
    {
        [JsonProperty("isOK")]
        public bool IsOK { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("rates")]
        public List<ResponseCurrencyRateDTOTest> Rates { get; set; }
    }
}
