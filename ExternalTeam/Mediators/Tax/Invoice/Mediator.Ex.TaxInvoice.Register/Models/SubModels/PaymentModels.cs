
using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class RequestPayment
    {
        /// <summary>
        /// شماره سوییچ پرداخت
        /// </summary>
        [JsonProperty("iinn")]
        public string Iinn { get; set; }

        /// <summary>
        /// شماره پذیرنده فروشگاهی
        /// </summary>
        [JsonProperty("acn")]
        public string Acn { get; set; }

        /// <summary>
        /// شماره پایانه
        /// </summary>
        [JsonProperty("trmn")]
        public string Trmn { get; set; }

        /// <summary>
        /// روش پرداخت
        /// </summary>
        [JsonProperty("pmt")]
        public long? Pmt { get; set; }

        /// <summary>
        /// شماره پیگیری/شماره مرجع
        /// </summary>
        [JsonProperty("trn")]
        public string Trn { get; set; }

        /// <summary>
        /// شماره کارت پرداخت کننده صورتحساب
        /// </summary>
        [JsonProperty("pcn")]
        public string Pcn { get; set; }

        /// <summary>
        /// شماره/شناسه ملی/کد فراگیر اتباع غیر pid ایرانی پرداخت کننده صورتحساب
        /// </summary>
        [JsonProperty("pid")]
        public string Pid { get; set; }

        /// <summary>
        /// تاریخ و زمان پرداخت
        /// </summary>
        [JsonProperty("pdt")]
        public string Pdt { get; set; }

        /// <summary>
        /// مبلغ پرداختی
        /// </summary>
        [JsonProperty("pv")]
        public long? Pv { get; set; }
    }
}
