using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.UnblockTransferDepositBroker.Models
{
    internal class OutputRequest
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("destinationDepositNumber")]
        public string DestinationDepositNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("actionNumber")]
        public string ActionNumber { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("billPaymentId")]
        public string BillPaymentId { get; set; }

        [JsonProperty("isUnblockRemainAmount")]
        public bool? IsUnblockRemainAmount { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                UniqueNumber = data.UniqueNumber,
                NationalCode = data.NationalCode,
                ActionNumber = data.ActionNumber,
                Amount = data.Amount,
                Comment = data.Comment,
                TransactionId = data.TransactionId,
                BillPaymentId = data.BillPaymentId,
                DestinationDepositNumber = data.DestinationDepositNumber,
                IsUnblockRemainAmount = data.IsUnblockRemainAmount ?? false
            };
        }
    }
}