using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ExtendApprovedLoanFile.Models
{
    internal class InputRequest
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
        public List<string> PeriodAmount { get; set; }

        /// <summary>
        /// سود مستتر
        /// </summary>
        public List<string> PeriodInterest { get; set; }

        /// <summary>
        /// تاریخ سررسید قسط
        /// </summary>
        public List<string> PeriodDate { get; set; }

        /// <summary>
        /// کد نحوه بازپرداخت
        /// </summary>
        public string PaymentTypeCode { get; set; }

        /// <summary>
        /// تعداد اقساط
        /// </summary>
        public int? ApprovedInstallmentCount { get; set; }

        /// <summary>
        /// شماره مصوبه
        /// </summary>
        public string SpecialSanctionNumber { get; set; }

        /// <summary>
        /// شماره سریال
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// نرخ ترجیحی
        /// </summary>
        public int? PreferedRate { get; set; }

        /// <summary>
        /// کد مرجع تصویب
        /// </summary>
        public int? ApprovalRefrence { get; set; }

        /// <summary>
        /// دوره تنفس
        /// </summary>
        public int? BreakPeriod { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// سپرده بیمه
        /// </summary>
        public string LifeInsuranceDepositNumber { get; set; }
    }
}