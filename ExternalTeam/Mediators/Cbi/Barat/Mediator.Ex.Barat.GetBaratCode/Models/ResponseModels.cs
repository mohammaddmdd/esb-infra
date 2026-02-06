using Mediator.Ex.Barat.GetBaratCode.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Barat.GetBaratCode.Models
{
    public class Response
    {
        [JsonProperty("dateTime")]
        public string DateTime { get; set; }
        
        [JsonProperty("retCode")]
        public string ReturnCode { get; set; }
        
        [JsonProperty("retDesc")]
        public string ReturnDescription { get; set; }
        
        [JsonProperty("httpStatus")]
        public string HttpStatus { get; set; }
        
        [JsonProperty("sepamBaratNumber")]
        public string SepamBaratNumber { get; set; }
        
        [JsonProperty("sepamTrackId")]
        public string SepamTrackId { get; set; }
        
        [JsonProperty("codeGenerateBaratResponseDto")]
        public BaratResponse CodeGenerateBaratResponseDto { get; set; }
    }
}
