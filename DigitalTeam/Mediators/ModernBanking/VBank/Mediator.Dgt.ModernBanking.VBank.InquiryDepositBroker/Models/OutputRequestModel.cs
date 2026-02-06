using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models
{
    internal class OutputRequest
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("createDateRange")]
        public OutputDateRange CreateDateRange { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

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
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
                Status = data.Status,
                UniqueNumber = data.UniqueNumber,
                CreateDateRange = OutputDateRange.Create(data.CreateDateRange, logger)
            };
        }
    }
}
