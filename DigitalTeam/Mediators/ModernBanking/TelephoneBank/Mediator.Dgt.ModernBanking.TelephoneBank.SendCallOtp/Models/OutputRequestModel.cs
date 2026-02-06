using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendCallOtp.Models
{
    internal class OutputRequest
    {
        [JsonProperty("destPhoneNumber")]
        public string DestinationPhoneNumber { get; set; }

        [JsonProperty("otpCode")]
        public string OtpCode { get; set; }

        [JsonProperty("otpType")]
        public int OtpType { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                DestinationPhoneNumber = data.DestinationPhoneNumber,
                OtpCode = data.OtpCode,
                OtpType = data.OtpType
            };
        }
    }
}