using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels
{
    public class ResponseInvoice
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("payableAmount")]
        public decimal? PayableAmount { get; set; }

        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("userSrv")]
        public ResponseUser UserSrv { get; set; }

        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }

        [JsonProperty("subInvoices")]
        public List<ResponseInvoice> SubInvoices { get; set; }

        [JsonProperty("billNumber")]
        public string BillNumber { get; set; }
    }
}