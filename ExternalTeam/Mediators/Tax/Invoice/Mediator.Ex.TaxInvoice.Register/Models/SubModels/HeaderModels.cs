using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class RequestHeader
    {
        /// <summary>
        /// کد شعبه فروشنده
        /// </summary>
        [JsonProperty("sbc")]
        public string Sbc { get; set; }

        /// <summary>
        /// "شماره/شناسه ملی/شناسه مشارکت مدنی/کد فراگیر"
        /// </summary>
        [JsonProperty("bid")]
        public string Bid { get; set; }

        /// <summary>
        /// کد پستی خریدار
        /// </summary>        
        [JsonProperty("bpc")]
        public string Bpc { get; set; }

        /// <summary>
        ///کد شعبه خریدار 
        /// </summary>
        [JsonProperty("bbc")]
        public string Bbc { get; set; }

        /// <summary>
        /// شماره گذرنامه خریدار
        /// </summary>
        [JsonProperty("bpn")]
        public string Bpn { get; set; }

        /// <summary>
        /// نوع پرواز
        /// </summary>
        [JsonProperty("ft")]
        public long? Ft { get; set; }

        /// <summary>
        /// شماره پروانه گمرکی
        /// </summary>
        [JsonProperty("scln")]
        public string Scln { get; set; }

        /// <summary>
        /// کد گمرک محل اظهار فروشنده
        /// </summary>
        [JsonProperty("scc")]
        public string Scc { get; set; }

        /// <summary>
        /// شناسه یکتای ثبت قرارداد فروشنده
        /// </summary>
        [JsonProperty("crn")]
        public string Crn { get; set; }

        /// <summary>
        /// شماره کوتاژ اظهارنامه گمرکی
        /// </summary>
        [JsonProperty("cdcn")]
        public string Cdcn { get; set; }

        /// <summary>
        /// تاریخ کوتاژ اظهارنامه گمرکی
        /// </summary>
        [JsonProperty("cdcd")]
        public long? Cdcd { get; set; }

        /// <summary>
        /// شماره اشتراک/ شناسه قبض بهره بردار
        /// </summary>
        [JsonProperty("billId")]
        public string BillId { get; set; }

        /// <summary>
        /// مجموع مبلغ قبل از کسر تخفیف
        /// </summary>
        [JsonProperty("tprdis")]
        public long? Tprdis { get; set; }

        /// <summary>
        /// مجموع تخفیفات
        /// </summary>
        [JsonProperty("tdis")]
        public long? Tdis { get; set; }

        /// <summary>
        /// مجموع مبلغ پس از کسر تخفیف
        /// </summary>
        [JsonProperty("tadis")]
        public long? Tadis { get; set; }

        /// <summary>
        /// مجموع مالیات بر ارزش افزوده
        /// </summary>
        [JsonProperty("tvam")]
        public long Tvam { get; set; }

        /// <summary>
        /// مجموع سایر مالیات، عوارض و وجوه قانونی
        /// </summary>
        [JsonProperty("todam")]
        public long? Todam { get; set; }

        /// <summary>
        /// مجموع صورتحساب
        /// </summary>
        [JsonProperty("tbill")]
        public long Tbill { get; set; }

        /// <summary>
        /// مجموع وزن خالص
        /// </summary>
        [JsonProperty("tonw")]
        public long? Tonw { get; set; }

        /// <summary>
        /// مجموع ارزش ریالی
        /// </summary>
        [JsonProperty("torv")]
        public long? Torv { get; set; }

        /// <summary>
        /// مجموع ارزش ارزی
        /// </summary>
        [JsonProperty("tocv")]
        public long? Tocv { get; set; }

        /// <summary>
        /// روش تسویه
        /// </summary>
        [JsonProperty("setm")]
        public long? Setm { get; set; }

        /// <summary>
        /// مبلغ پرداختی نقدی
        /// </summary>
        [JsonProperty("cap")]
        public long? Cap { get; set; }

        /// <summary>
        /// مبلغ نسیه
        /// </summary>
        [JsonProperty("insp")]
        public long? Insp { get; set; }

        /// <summary>
        /// مجموع سهم مالیات بر ارزش افزوده از پرداخت
        /// </summary>
        [JsonProperty("tvop")]
        public long? Tvop { get; set; }

        /// <summary>
        /// شماره منحصر به فرد مالیاتی
        /// </summary>
        [JsonProperty("taxId")]
        public string TaxId { get; set; }

        /// <summary>
        /// تاریخ و زمان صدورصورتحساب میلادی
        /// </summary>
        [JsonProperty("inDaTim")]
        public long InDaTim { get; set; }

        /// <summary>
        /// نوع صورتحساب
        /// </summary>
        [JsonProperty("inty")]
        public long Inty { get; set; }

        /// <summary>
        /// سریال صورتحساب داخلی حافظه  مالیاتی
        /// </summary>
        [JsonProperty("inno")]
        public string Inno { get; set; }

        /// <summary>
        /// شماره منحصر به فرد مالیاتی  صورتحساب مرجع
        /// </summary>
        [JsonProperty("irTaxId")]
        public string IrTaxId { get; set; }

        /// <summary>
        /// الگوی صورتحساب
        /// </summary>
        [JsonProperty("inp")]
        public long Inp { get; set; }

        /// <summary>
        /// موضوع صورتحساب
        /// </summary>
        [JsonProperty("ins")]
        public long Ins { get; set; }

        /// <summary>
        /// شماره اقتصادی فروشنده
        /// </summary>
        [JsonProperty("tins")]
        public string Tins { get; set; }

        /// <summary>
        /// شماره اقتصادی خریدار
        /// </summary>
        [JsonProperty("tinb")]
        public string Tinb { get; set; }

        /// <summary>
        /// نوع شخص خریدار
        /// </summary>
        [JsonProperty("tob")]
        public long? Tob { get; set; }

        /// <summary>
        /// مالیات موضوع ماده17
        /// </summary>
        [JsonProperty("tax17")]
        public long? Tax17 { get; set; }

        /// <summary>
        /// تاریخ و زمان ایجاد صورتحساب میلادی
        /// </summary>
        [JsonProperty("inDati2m")]
        public long? InDati2m { get; set; }

    }
}

