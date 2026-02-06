using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.CreateloanFile.Models
{
    public interface IRequestBody { }

    public class RequestModel : IRequestBody
    {
        [Description("شماره مشتری")]
        [JsonProperty(Required = Required.Always)]
        public long CustomerNumber { get; set; }

        [Description("کد نوع تسهیلات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FacilityCode { get; set; }

        [Description("دوره تنفس به روز")]
        public int? BreakPeriod { get; set; }

        [Description("کد بخش اقتصادی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EconomicCode { get; set; }

        [Description("مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [Description("کد علت درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReasonTypeCode { get; set; }

        [Description("کد ارز")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }

        [Description("مدت")]
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }

        [Description("سپرده واریز و برداشت")]
        public string GrantDepositNumber { get; set; }

        [Description("عنوان شرایط اعطا")]
        public string GrantConditionTitle { get; set; }

        [Description("شرح")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [Description("تعداد اقساط")]
        public int? InstallmentCount { get; set; }

        [Description("فاصله میان اقساط")]
        public int? InstallmentPeriod { get; set; }

        [Description("شماره مشتری ضامن")]
        public List<string> Guarantor { get; set; }

        [Description("درصد ضمانت")]
        public List<string> GuaranteePercent { get; set; }

        [Description("مبلغ اقساط")]
        public List<string> PeriodAmount { get; set; }

        [Description("سود قسط")]
        public List<string> Interest { get; set; }

        [Description("سررسید قسط")]
        public List<string> Date { get; set; }

        [Description("کد منبع")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ResourceCode { get; set; }

        [Description("پرداخت نامنظم")]
        public bool? IsProgressive { get; set; }

        [Description("نرخ ترجیحی")]
        public int? PreferedRate { get; set; }

        [Description("سپرده")]
        public string DepositNumber { get; set; }

        [Description("سپرده دارای امتیاز")]
        public string RuleDepositNumber { get; set; }

        [Description("ضریب برابری")]
        public int? Rate { get; set; }

        [Description("ضریب ترجیحی")]
        public int? BonusRate { get; set; }

        [Description("مدت پرونده به روز")]
        public int? LoanFileDayDuration { get; set; }

        [Description("تاریخ پایان سپرده گذاری")]
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string EndDepositDate { get; set; }

        [Description("تاریخ شروع سپرده گذاری")]
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string StartDepositDate { get; set; }

        [Description("کد نوع قرارداد")]
        public int? ContractTypeCode { get; set; }

        [Description("محل استفاده")]
        public string Location { get; set; }

        [Description("کد نوع فرعی تسهیلات")]
        public string SecondaryTypeCode { get; set; }

        [Description("کد بخش")]
        public string SectionCode { get; set; }

        [Description("دوره تنفس به ماه")]
        public int? BreakPeriodToMonth { get; set; }

        [Description("شماره سپرده/کد سرفصل حساب اصلی تسهیلات")]
        public string MainResource { get; set; }

        [Description("شماره سپرده/کد سرفصل بازگشت منابع")]
        public string PaymentResource { get; set; }

        [Description("نوع وجوه: سپرده/سرفصل")]
        public string VojoohType { get; set; }

        [Description("شناسه منحصر به فرد")]
        public string ManualId { get; set; }

        [Description("سپرده های شخص ثالث")]
        public string ThirdPartyDepositNumber { get; set; }

        [Description("درصد های شخص ثالث")]
        public string Percent { get; set; }

        [Description("افزودن رند در شخص ثالث")]
        public bool? AddedRound { get; set; }
    }
}
