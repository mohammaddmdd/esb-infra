using Newtonsoft.Json;

namespace Mediator.In.Cms.CardAccountPaymentsList.Models
{
    public class OutputRequest
    {

        [JsonProperty("fileNumber", NullValueHandling = NullValueHandling.Ignore)]
        public long? FileNumber { get; set; }

        [JsonProperty("firstResult")]
        public int FirstResult { get; set; }

        [JsonProperty("maxResult")]
        public int MaxResult { get; set; }

        [JsonProperty("paymentDateFrom")]
        public string PaymentDateFrom { get; set; }

        [JsonProperty("paymentDateTo")]
        public string PaymentDateTo { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("cardPAN", NullValueHandling = NullValueHandling.Ignore)]
        public string CardPAN { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                FileNumber = inputRequest.FileNumber,
                FirstResult = inputRequest.FirstResult,
                MaxResult = inputRequest.MaxResult,
                PaymentDateFrom = inputRequest.PaymentDateFrom,
                PaymentDateTo = inputRequest.PaymentDateTo,
                TransactionId = inputRequest.TransactionId,
                CardPAN = inputRequest.CardPAN
            };
        }

    }
}