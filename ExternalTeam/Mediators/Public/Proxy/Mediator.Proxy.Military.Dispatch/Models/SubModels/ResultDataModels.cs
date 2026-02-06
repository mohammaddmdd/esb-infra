using Newtonsoft.Json;

namespace Mediator.Proxy.Military.Dispatch.Models.SubModels
{
    public class ResponseResultData
    {
        public string Description { get; set; }

        public string Result { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExpirationDate { get; set; }
    }

    public class DgtResponseResultData
    {
        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public long Count { get; set; }

        public DgtInnerResult Result { get; set; }
       
    }

    public class DgtInnerResult
    {
        public string Result { get; set; }

        public string Description { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExpirationDate { get; set; }
    }
}
