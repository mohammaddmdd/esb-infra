using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Satna.SearchSatnaDetails.FindSourceIban.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Iban { get; set; }
    }
}