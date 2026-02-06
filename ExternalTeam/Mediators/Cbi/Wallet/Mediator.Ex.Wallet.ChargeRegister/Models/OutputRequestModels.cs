using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeRegister.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        [JsonProperty("personalWalletAccountNo")]
        public string PersonalWalletAccountNo { get; set; }

        [JsonProperty("depositNo")]
        public string DepositeNo { get; set; }

        [JsonProperty("amount")]
        public int Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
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
