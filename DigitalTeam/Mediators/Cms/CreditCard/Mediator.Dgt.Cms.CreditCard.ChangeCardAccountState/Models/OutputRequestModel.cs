using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.ChangeCardAccountState.Models
{
    internal class OutputRequest
    {
        [JsonProperty("fileNumber")]
        public long FileNumber { get; set; }

        [JsonProperty("newState")]
        public int NewState { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                FileNumber = inputRequest.FileNumber,
                NewState = inputRequest.NewState,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
