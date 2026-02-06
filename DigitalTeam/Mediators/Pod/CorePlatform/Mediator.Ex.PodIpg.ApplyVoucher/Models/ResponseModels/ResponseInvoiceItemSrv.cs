using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels
{
    public class ResponseInvoiceItemSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("productSrv")]
        public ResponseProductSrv Product { get; set; }

        [JsonProperty("productShortSrv")]
        public ResponseProductShortSrv ProductShort { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public long? Quantity { get; set; }

        [JsonProperty("discount")]
        public decimal? Discount { get; set; }

        [JsonProperty("voucherUsageSrvs")]
        public List<ResponseVoucherUsageSrv> VoucherUsageSrvs { get; set; }
    }
}
