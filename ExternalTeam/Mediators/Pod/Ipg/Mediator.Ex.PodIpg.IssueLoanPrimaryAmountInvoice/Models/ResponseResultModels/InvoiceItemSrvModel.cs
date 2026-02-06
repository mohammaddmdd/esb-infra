using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseInvoiceItemSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("productSrv")]
        public ResponseProductSrv ProductSrv { get; set; }

        [JsonProperty("productShortSrv")]
        public ResponseProductShortSrv ProductShortSrv { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public decimal? Quantity { get; set; }

        [JsonProperty("discount")]
        public decimal? Discount { get; set; }

        [JsonProperty("voucherUsageSrvs")]
        public List<ResponseVoucherUsageSrv> VoucherUsageSrvs { get; set; }
    }
}
