using Mediator.Ex.Vekalati.SaleCar.Escrow.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Vekalati.SaleCar.Escrow.Models
{
    public class Response
    {
        [JsonProperty("settings")]
        public Setting Settings { get; set; }

        [JsonProperty("data")]
        public bool? Data { get; set; }
    }
}
