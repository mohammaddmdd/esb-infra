using Newtonsoft.Json;

namespace Mediator.In.Hamyari.CreateLegalCustomer.Models
{
    public class ResponseModel
    {
        [JsonProperty("requestVersion")]
        public string RequestVersion { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }
    }

    public class ErrorResponseModel
    {
        public object ModelStateErrors { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
