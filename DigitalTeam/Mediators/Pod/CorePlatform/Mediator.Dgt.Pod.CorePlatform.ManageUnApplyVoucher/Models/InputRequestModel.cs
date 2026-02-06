using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        /// <summary>
        /// لیست کد بن تخفیف
        /// </summary>
        public List<string> VoucherHash { get; set; }
    }
}