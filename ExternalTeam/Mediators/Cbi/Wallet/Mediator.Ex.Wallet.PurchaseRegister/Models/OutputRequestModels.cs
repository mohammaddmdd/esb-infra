using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PurchaseRegister.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        [JsonProperty("personalWalletAccountNo")]
        public string PersonalWalletAccountNo { get; set; }

        [JsonProperty("commercialWalletAccountNo")]
        public string CommercialWalletAccountNo { get; set; }

        [JsonProperty("terminalID")]
        public int? TerminalID { get; set; }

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
                RequestNo = inputRequest.RequestNo,
                TerminalID = inputRequest.TerminalID,
                Description = inputRequest.Description,
                CommercialWalletAccountNo = inputRequest.CommercialWalletAccountNo,
                PersonalWalletAccountNo = inputRequest.PersonalWalletAccountNo,
            };
        }
    }
}
