using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Models
{ 
    public class OutputRequestTest
    {
        [JsonProperty("mobileNo")]
        public string MobileNo { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                MobileNo = inputRequest.MobileNo,
                NationalCode = inputRequest.NationalCode
            };
        }
    }
}
