using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models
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
        public List<ResponseNewCurrencyRateDTOTest> Rates { get; set; }
    }
}
