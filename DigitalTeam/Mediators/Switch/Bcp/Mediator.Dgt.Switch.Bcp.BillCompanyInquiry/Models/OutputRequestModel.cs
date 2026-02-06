using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models
{
    internal class OutputRequest
    {
        [JsonProperty("BillId")]
        public long BillId { get; set; }

        [JsonProperty("PaymentId", NullValueHandling = NullValueHandling.Ignore)]
        public long? PaymentId { get; set; }

        [JsonProperty("Guid")]
        public string Guid { get; set; }

        [JsonProperty("Sender")]
        public string Sender { get; set; }

        [JsonProperty("V_PAGE")]
        public long PageNumber { get; set; }

        [JsonProperty("V_SIZE")]
        public long PageSize { get; set; }

        [JsonProperty("DateFrom", NullValueHandling = NullValueHandling.Ignore)]
        public string FromDate { get; set; }

        [JsonProperty("DateTo", NullValueHandling = NullValueHandling.Ignore)]
        public string ToDate { get; set; }

        public static OutputRequest Create(InputRequest data, string guid, string sender, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                BillId = data.BillId,
                PaymentId = data.PaymentId,
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
                Guid = guid,
                Sender = sender,
                FromDate = string.IsNullOrWhiteSpace(data.FromDate) ? null : data.FromDate.ReplaceRegex("/", "", logger),
                ToDate = string.IsNullOrWhiteSpace(data.ToDate) ? null : data.ToDate.ReplaceRegex("/", "", logger)
            };
        }
    }
}