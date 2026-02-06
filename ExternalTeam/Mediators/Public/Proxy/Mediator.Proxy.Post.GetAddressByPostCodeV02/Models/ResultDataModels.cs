using Newtonsoft.Json;

namespace Mediator.Proxy.Post.GetAddressByPostCodeV02.Models
{
    public class ResultData
    {
        public long ClientRowID { get; set; }

        public string PostCode { get; set; }

        [JsonProperty("Succ")]
        public bool IsSuccess { get; set; }

        public SubResult Result { get; set; }                
    }
}
