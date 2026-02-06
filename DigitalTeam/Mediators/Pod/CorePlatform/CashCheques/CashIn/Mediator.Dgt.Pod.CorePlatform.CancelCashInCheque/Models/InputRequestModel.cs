using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelCashInCheque.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره یکتا تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// RequestTransactionId
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime InsertDate { get; set; }

        /// <summary>
        /// مبلغ چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        /// <summary>
        /// شبای مقصد
        /// </summary>
        public string DestinationIban { get; set; }

        /// <summary>
        /// شبای مبدا
        /// </summary>
        public string SourceIban { get; set; }

        /// <summary>
        /// شناسه صیادی چک
        /// </summary>
        public string SayadId { get; set; }

        public string CashType { get; set; }
    }
}