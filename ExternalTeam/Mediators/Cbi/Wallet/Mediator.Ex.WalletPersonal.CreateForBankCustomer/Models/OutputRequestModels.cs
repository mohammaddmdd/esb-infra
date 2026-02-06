using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models
{
    public class OutputRequest
    {     
        [JsonProperty("productID")]
        public string ProductID { get; set; }
        [JsonProperty("mobileNo")]
        public string MobileNo { get; set; }
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                ProductID = inputRequest.ProductID,
                MobileNo = inputRequest.MobileNo,
                NationalCode = inputRequest.NationalCode,
            };
        }
    }
}
