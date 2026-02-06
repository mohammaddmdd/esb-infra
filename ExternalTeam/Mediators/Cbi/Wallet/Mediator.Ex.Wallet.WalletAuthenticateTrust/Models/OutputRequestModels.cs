using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.WalletAuthenticateTrust.Models
{
    public class OutputRequest
    {
        [JsonProperty("mobileNo")]
        public string MobileNo { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                MobileNo = inputRequest.MobileNo,
                NationalCode = inputRequest.NationalCode
            };
        }
    }
}
