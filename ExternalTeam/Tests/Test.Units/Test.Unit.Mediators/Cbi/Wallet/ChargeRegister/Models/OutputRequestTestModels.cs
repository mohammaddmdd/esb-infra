using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        [JsonProperty("personalWalletAccountNo")]
        public string PersonalWalletAccountNo { get; set; }

        [JsonProperty("depositeNo")]
        public string DepositeNo { get; set; }

        [JsonProperty("amount")]
        public int Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                RequestNo = inputRequest.RequestNo,
                PersonalWalletAccountNo = inputRequest.PersonalWalletAccountNo,
                DepositeNo = inputRequest.DepositeNo,
                Amount = inputRequest.Amount,
                Description = inputRequest.Description
            };
        }
    }
}
