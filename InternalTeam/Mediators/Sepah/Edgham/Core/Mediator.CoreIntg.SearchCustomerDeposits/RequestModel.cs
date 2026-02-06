using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CoreIntg.SearchCustomerDeposits
{
    public class RequestModel : CoreEdghamRequest
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره ملی/شناسه ملی")]
        public string NationalCode { get; set; }

        /// <summary>
        /// حقیقی 0، حقوقی 1، اتباع 2
        /// </summary>
        [Description("نوع مشتری")]
        [JsonProperty(Required = Required.Always)]
        public short CustomerType { get; set; }

        [Description("نام کاربری")]
        public string UserName { get; set; }

        [Description("نام بانک")]
        public string BankName { get; set; }

        [Description("آدرس شبکه")]
        public string IPAdresess { get; set; }

        [Description("کد شعبه")]
        public string BranchCode { get; set; }
    }
}
