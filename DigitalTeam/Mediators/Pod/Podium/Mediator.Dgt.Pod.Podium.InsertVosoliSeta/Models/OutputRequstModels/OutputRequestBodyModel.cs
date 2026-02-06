using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.OutputRequstModels
{
    public class OutputRequestBody
    {
        [JsonProperty("billId")]
        public string BillId { get; set; }

        [JsonProperty("paymentCode")]
        public string PaymentId { get; set; }

        [JsonProperty("invoiceId")]
        public string InvoiceId { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("merchantTypePayment")]
        public string MerchantTypePayment { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("trackId")]
        public string TrackerId { get; set; }

        [JsonProperty("refCode")]
        public string ReferenceCode { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        internal static OutputRequestBody Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestBody
            {
                BillId = inputRequest.BillId,
                PaymentId = inputRequest.PaymentId,
                InvoiceId = inputRequest.InvoiceId,
                Amount = inputRequest.Amount,
                MerchantTypePayment = inputRequest.MerchantTypePayment,
                TransactionDate = inputRequest.TransactionDate.ReplaceRegex("/", "", logger),
                TrackerId = inputRequest.TrackerId,
                ReferenceCode = inputRequest.ReferenceCode,
                TerminalNumber = inputRequest.TerminalNumber,
                Status = inputRequest.Status.ToString()
            };
        }
    }
}
