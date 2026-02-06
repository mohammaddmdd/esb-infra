using Newtonsoft.Json;

namespace Mediator.Shaparak.TransferConfirmationSyncAcquirer.Models
{
    public class OutputRequest
    {
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        public static OutputRequest Set(InputRequest  inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                TransactionId = inputRequest.ShaparakTID,
                RegistrationDate = inputRequest.RegisterDate
            };
        }
    }
}
