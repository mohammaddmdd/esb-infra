using Newtonsoft.Json;

namespace Mediator.Hamyari.CreateRealCustomer
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
    }
    public class ResultDataModel
    {
        public long? RequestVersion { get; set; }
        public string SerialNumber { get; set; }
    }
}
