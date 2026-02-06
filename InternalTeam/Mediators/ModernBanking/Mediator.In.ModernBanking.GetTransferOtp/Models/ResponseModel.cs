
using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.ModernBanking.GetTransferOtp.Models
{
    
    public class ResponseModel {
        [JsonProperty("otp")]
        public string Otp { get; set; }

    }
   
   public class ErrorResponseModel
    {
        public Validations Validations { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

    }

    public class Validations
    {
        [JsonProperty("input.ReturnMode")]
        public string[] InputReturnMode { get; set; }
      
    }
}
