using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// شماره پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileNumber { get; set; }

        /// <summary>
        /// مدت تمدید (ماه)
        /// </summary>
        public int? ExtendDuration { get; set; }

        /// <summary>
        /// محل استفاده
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// مبلغ قسط
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<string> PeriodAmount { get; set; }

        /// <summary>
        /// سود مستتر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<string> PeriodInterest { get; set; }

        /// <summary>
        /// تاریخ سررسید قسط
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<string> PeriodDate { get; set; }
    }
}
