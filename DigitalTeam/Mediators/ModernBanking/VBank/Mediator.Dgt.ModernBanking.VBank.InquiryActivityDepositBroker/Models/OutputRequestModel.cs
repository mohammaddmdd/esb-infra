using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models
{
    internal class OutputRequest
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("actionNumber")]
        public string ActionNumber { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("action")]
        public int? Action { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("createDateRange")]
        public OutputDateRange CreateDateRange { get; set; }

        [JsonProperty("pageNumber")]
        public int PageNumber { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        public static OutputRequest Create(InputRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                UniqueNumber = data.UniqueNumber,
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                NationalCode = data.NationalCode,
                ActionNumber = data.ActionNumber,
                TransactionId = data.TransactionId,
                Action = data.Action,
                Amount = data.Amount,
                CreateDateRange = OutputDateRange.Create(data.CreateDateRange, logger),
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
            };
        }
    }
}
