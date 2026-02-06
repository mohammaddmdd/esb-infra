using Mediator.In.CCA.PayDividend.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.CCA.PayDividend.Models
{
    public class InputRequest
    {
        /// <summary>
        /// عنوان درخواست پرداخت سود سهام
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTitle { get; set; }

        /// <summary>
        /// شماره قرارداد پرداخت سود سهام
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long CRPContractNumber { get; set; }

        /// <summary>
        /// شماره مشتری حقوقی پرداخت کننده سود سهام
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long CustomerNumber { get; set; }

        /// <summary>
        /// تاریخ اعتبار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string ValidateDate { get; set; }

        /// <summary>
        /// دوره پرداخت
        /// </summary>
        public string PaymentPeriod { get; set; }

        /// <summary>
        /// لیست سهامداران جهت پرداخت سود سهام به آن ها
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputRequestDetail> RequestDetails { get; set; }
    }
}