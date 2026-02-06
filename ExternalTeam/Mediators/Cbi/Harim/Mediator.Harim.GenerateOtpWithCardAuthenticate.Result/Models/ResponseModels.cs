using Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Models
{
    public class BaseEsbResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class OtpResponse
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public string MobileNumber { get; set; }

        public string OtpTimeout { get; set; }

        public string Otp { get; set; }
    }

    public class IpgResponse : BaseEsbResponse
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CardAuthenticateResponseResultData ResultData { get; set; }
    }        
}
