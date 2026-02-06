using Mediator.Ex.Rate.GetRatesOld.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Rate.GetRatesOld.Models
{
    public class Response
    {
        [JsonProperty("isOK")]
        public bool IsOK { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("rates")]
        public List<ResponseCurrencyRateDTO> Rates { get; set; }
    }
}
