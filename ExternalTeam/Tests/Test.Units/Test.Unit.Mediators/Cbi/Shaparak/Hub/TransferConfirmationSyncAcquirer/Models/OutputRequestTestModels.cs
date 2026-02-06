using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestTest
            {
                Amount = inputRequest.Amount,
                TransactionId = inputRequest.ShaparakTID,
                RegistrationDate = inputRequest.RegisterDate
            };
        }
    }
}
