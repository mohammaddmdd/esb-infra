using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Models
{
    public class InputRequestTest
    {
        /// <summary>
        ///شناسه فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        public string Wallet { get; set; }

        /// <summary>
        ///لیست شناسه کاربری تفویض کننده
        /// </summary>
        public List<string> DelegatorIds { get; set; }

        /// <summary>
        ///لیست کد hash اعتبار مورد نظر را مشخص می نماید
        /// </summary>
        public List<string> DelegationHashes { get; set; }

        /// <summary>
        ///پرداخت فقط از طریق تفویض
        /// </summary>
        public bool? ForceDelegation { get; set; }

        /// <summary>
        /// توکن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Token { get; set; }
    }
}
