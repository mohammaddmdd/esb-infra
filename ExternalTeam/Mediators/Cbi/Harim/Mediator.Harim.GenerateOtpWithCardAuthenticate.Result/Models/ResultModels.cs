using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ReferenceNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SeqNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MobileNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OtpTimeout { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Otp { get; set; }

        public static Result Create(OtpResponse otpResponse, IpgResponse ipgResponse)
        {
            if (otpResponse is null || ipgResponse is null)
                return null;

            return new Result
            {
                RsCode = otpResponse.RsCode,
                IsSuccess = otpResponse.IsSuccess,
                Message = otpResponse.Message,
                ReferenceNumber = ipgResponse.ResultData?.RefNumber.ToSafeString(),
                SeqNumber = ipgResponse.ResultData?.SeqNumber.ToSafeString(),
                TransDate = ipgResponse.ResultData?.TransDate,
                MobileNumber = otpResponse.MobileNumber,
                OtpTimeout = otpResponse.OtpTimeout,
                Otp = otpResponse.Otp,
            };
        }

        public static Result Create(OtpResponse otpResponse)
        {
            if (otpResponse is null)
                return null;

            return new Result
            {
                RsCode = otpResponse.RsCode,
                IsSuccess = otpResponse.IsSuccess,
                Message = otpResponse.Message,
            };
        }
    }
}
