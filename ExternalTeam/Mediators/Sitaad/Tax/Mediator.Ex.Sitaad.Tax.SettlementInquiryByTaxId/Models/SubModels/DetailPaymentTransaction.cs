using Newtonsoft.Json;
using System.DirectoryServices;


namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class DetailPaymentTransactionResponse
    {
        [JsonProperty("switchNumber")]
        public string SwitchNumber { get; set; }

        [JsonProperty("acceptanceNumber")]
        public string AcceptanceNumber { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("payerCardNumber")]
        public string PayerCardNumber { get; set; }

        [JsonProperty("payerIdentity")]
        public string PayerIdentity { get; set; }

        [JsonProperty("paymentMethod")]
        public string PaymentMethod { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("transactionDate")]
        public DateTime? TransactionDate { get; set; }
    }

    public class DetailPaymentTransactionResult
    {
        public string SwitchNumber { get; set; }
        public string AcceptanceNumber { get; set; }
        public string TerminalNumber { get; set; }
        public string TrackingNumber { get; set; }
        public string PayerCardNumber { get; set; }
        public string PayerIdentity { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? TransactionDate { get; set; }

        public static DetailPaymentTransactionResult Create(DetailPaymentTransactionResponse response)
        {
            if(response is null)
                return null;

            return new DetailPaymentTransactionResult
            {
                SwitchNumber = response.SwitchNumber,
                AcceptanceNumber = response.AcceptanceNumber,
                TerminalNumber = response.TerminalNumber,
                TrackingNumber = response.TrackingNumber,
                TransactionDate = response.TransactionDate,
                Amount = response.Amount,
                PayerCardNumber = response.PayerCardNumber,
                PaymentMethod = response.PaymentMethod,
                ReferenceNumber = response.ReferenceNumber,
                PayerIdentity = response.PayerIdentity,
            };
        }
    }
}
