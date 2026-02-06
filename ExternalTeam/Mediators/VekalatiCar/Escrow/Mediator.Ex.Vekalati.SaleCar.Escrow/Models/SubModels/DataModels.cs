

using Newtonsoft.Json;

namespace Mediator.Ex.Vekalati.SaleCar.Escrow.Models.SubModels
{
    public class Data
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("httpStatus")]
        public long? HttpStatus { get; set; }
    }
}
