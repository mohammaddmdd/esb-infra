using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models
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
                CreateDateRange = OutputDateRange.Create(data.CreateDateRange, logger),
                PageNumber = data.PageNumber,
                PageSize = data.PageSize
            };
        }
    }
}