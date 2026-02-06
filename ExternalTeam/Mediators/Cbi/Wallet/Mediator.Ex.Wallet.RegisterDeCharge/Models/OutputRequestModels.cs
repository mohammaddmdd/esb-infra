using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        [JsonProperty("personalWalletAccountNo")]
        public string PersonalWalletAccountNo { get; set; }

        [JsonProperty("depositeNo")]
        public string DepositeNo { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest()
            {
                Amount = inputRequest.Amount,
                Description = inputRequest.Description,
                DepositeNo = inputRequest.DepositeNo,
                PersonalWalletAccountNo = inputRequest.PersonalWalletAccountNo,
                RequestNo = inputRequest.RequestNo
            };
        }
    }
}
