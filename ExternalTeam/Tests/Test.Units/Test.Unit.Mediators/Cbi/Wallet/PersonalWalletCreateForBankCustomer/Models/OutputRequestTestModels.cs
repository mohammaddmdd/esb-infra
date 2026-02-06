using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("productID")]
        public string ProductID { get; set; }
        [JsonProperty("mobileNo")]
        public string MobileNo { get; set; }
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest, string cellPhoneNumber)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                ProductID = inputRequest.ProductID,
                MobileNo = cellPhoneNumber,
                NationalCode = inputRequest.NationalCode,
            };
        }
    }
}
