using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.Card.ChangeCardGroup.Models
{
    public class OutputRequest
    {
        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }

        [JsonProperty("cardGroupCode")]
        public int CardGroupCode { get; set; }

        [JsonProperty("doingPassStateChange")]
        public bool? DoingPassStateChange { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                CardPAN = inputRequest.CardNumber,
                CardGroupCode = inputRequest.CardGroupCode,
                DoingPassStateChange = inputRequest.PassStateChange,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}