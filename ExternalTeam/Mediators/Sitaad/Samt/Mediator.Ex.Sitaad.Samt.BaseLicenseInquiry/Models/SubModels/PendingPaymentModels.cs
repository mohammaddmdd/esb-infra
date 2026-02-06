using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class PendingPayment
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("organ")]
        public PaymentOrgan Organ { get; set; }
    }
    #endregion

    #region Result
    public class PendingPaymentResult
    {
        public long? Id { get; set; }

        public long? Amount { get; set; }

        public string Title { get; set; }

        public PaymentOrganResult Organ { get; set; }

        public static PendingPaymentResult Create(PendingPayment pendingPayment)
        {
            if (pendingPayment is null)
                return null;

            return new PendingPaymentResult
            {
                Id = pendingPayment.Id,
                Amount = pendingPayment.Amount,
                Title = pendingPayment.Title,
                Organ = PaymentOrganResult.Create(pendingPayment.Organ),
            };
        }
    }
    #endregion
}
