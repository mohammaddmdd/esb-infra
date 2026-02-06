using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Models
{
    public class InputRequest
    {
        /// <summary>
        ///کد درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long RequestCode { get; set; }

        /// <summary>
        /// از تاریخ
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1194;")]
        public string FromDate { get; set; }

        /// <summary>
        /// تا تاریخ
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1194;")]
        public string ToDate { get; set; }

        /// <summary>
        ///سال
        /// </summary>
        public int? Year { get; set; }

        /// <summary>
        ///دوره
        /// </summary>
        public int? Cycle { get; set; }

        /// <summary>
        ///شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        ///شماره مشتری
        /// </summary>
        public long? CustomerNumber { get; set; }

        /// <summary>
        ///کدملی
        /// </summary>
        public string NationalCode { get; set; }
    }
}