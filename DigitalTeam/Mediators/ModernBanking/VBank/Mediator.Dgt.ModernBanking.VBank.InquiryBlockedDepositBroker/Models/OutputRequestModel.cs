using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models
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

        [JsonProperty("pageNumber")]
        public int PageNumber { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        public static OutputRequest Create(InputRequest data)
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
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
            };
        }
    }
}
