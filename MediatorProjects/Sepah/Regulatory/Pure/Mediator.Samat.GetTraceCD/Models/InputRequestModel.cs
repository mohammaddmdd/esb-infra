using System.ComponentModel;
using Mediator.Samat.GetTraceCD.Models.SubModels;

namespace Mediator.Samat.GetTraceCD.Models
{
    public class InputRequest
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("کد بانک")]
        public string bankCode { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("کد شعبه")]
        public string shobeCode { get; set; }

        //[JsonProperty(Required = Required.Always)]
        public Customer customer { get; set; }

        [Description("کد استثنا")]
        public string exceptionFlag { get; set; }

        [Description("شماره گواهی استعلام ماده 186 سازمان امور مالیاتی")]
        public string maliatEstNo { get; set; }

        [Description("مبلغ اصل تسهیلات")]
        public string orginalAmount { get; set; }

        [Description("نرخ ارز تسهیلات")]
        public string nerkhArz { get; set; }

        [Description("نوع عقد تسهیلات")]
        public string ghrType { get; set; }

        [Description("هدف از دریافت تسهیلات")]
        public string receiveGoal { get; set; }

        [Description("نوع درخواست تسهیلات/تعهدات مورد امهال")]
        public string tpRequest { get; set; }

        [Description("شماره پيگيري قرارداد قبلي(فقط مربوط به قراردادهاي امهالي تجديد/تبدیل)")]
        public string oldContractNum { get; set; }

    }
}
