
using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class RequestBody
    {
        /// <summary>
        /// شناسه کالا/خدمت
        /// </summary>
        [JsonProperty("sstId")]
        public string SstId { get; set; }

        /// <summary>
        /// شرح کالا/خدمت
        /// </summary>
        [JsonProperty("sstt")]
        public string Sstt { get; set; }

        /// <summary>
        /// تعداد/مقدار
        /// </summary>     
        [JsonProperty("am")]
        public long Am { get; set; }

        /// <summary>
        /// واحد اندازهگیری
        /// </summary>
        [JsonProperty("mu")] 
        public long? Mu { get; set; }

        /// <summary>
        /// وزن خالص
        /// </summary>
        [JsonProperty("nw")]
        public long? Nw { get; set; }

        /// <summary>
        /// مبلغ واحد
        /// </summary>
        [JsonProperty("fee")]
        public long? Fee { get; set; }

        /// <summary>
        /// میزان ارز
        /// </summary>
        [JsonProperty("cfee")]
        public long? Cfee { get; set; }

        /// <summary>
        /// نوع ارز
        /// </summary>
        [JsonProperty("cut")]
        public string Cut { get; set; }

        /// <summary>
        /// نرخ برابری ارز با ریال
        /// </summary>
        [JsonProperty("exr")]
        public long? Exr { get; set; }

        /// <summary>
        /// ارزش ریالی کالا
        /// </summary>
        [JsonProperty("ssrv")]
        public long? Ssrv { get; set; }

        /// <summary>
        /// ارزش ارزی کالا
        /// </summary>
        [JsonProperty("sscv")]
        public long? Sscv { get; set; }

        /// <summary>
        /// مبلغ قبل از تخفیف
        /// </summary>
        [JsonProperty("prdis")]
        public long? Prdis { get; set; }

        /// <summary>
        /// مبلغ تخفیف
        /// </summary>
        [JsonProperty("dis")]
        public long? Dis { get; set; }

        /// <summary>
        /// مبلغ بعد از تخفیف
        /// </summary>
        [JsonProperty("adis")]
        public long? Adis { get; set; }

        /// <summary>
        /// نرخ مالیات بر ارزش افزوده
        /// </summary     
        [JsonProperty("vra")]
        public long Vra { get; set; }

        /// <summary>
        /// مبلغ مالیات بر ارزش افزوده
        /// </summary>   
        [JsonProperty("vam")]
        public long Vam { get; set; }

        /// <summary>
        /// موضوع سایرمالیات و عوارض
        /// </summary>
        [JsonProperty("odt")]
        public string Odt { get; set; }

        /// <summary>
        /// نرخ سایر مالیات و عوارض
        /// </summary>
        [JsonProperty("odr")]
        public long? Odr { get; set; }

        /// <summary>
        /// مبلغ سایرمالیات و عوارض
        /// </summary>
        [JsonProperty("odam")]
        public long? Odam { get; set; }

        /// <summary>
        /// موضوع سایر وجوه قانونی
        /// </summary>
        [JsonProperty("olt")]
        public string Olt { get; set; }

        /// <summary>
        /// نرخ سایر وجوه قانونی
        /// </summary>
        [JsonProperty("olr")]
        public long? Olr { get; set; }

        /// <summary>
        /// مبلغ سایر وجوه قانونی
        /// </summary>
        [JsonProperty("olam")]
        public long? Olam { get; set; }

        /// <summary>
        /// اجرت ساخت
        /// </summary>
        [JsonProperty("consfee")]
        public long? Consfee { get; set; }

        /// <summary>
        /// سود فروشنده
        /// </summary>
        [JsonProperty("spro")]
        public long? Spro { get; set; }

        /// <summary>
        /// حق العمل
        /// </summary>
        [JsonProperty("bros")]
        public long? Bros { get; set; }

        /// <summary>
        /// جمع کل اجرت، حقالعمل و سود
        /// </summary>
        [JsonProperty("tcpbs")]
        public long? Tcpbs { get; set; }

        /// <summary>
        /// سهم نقدی از پرداخت
        /// </summary>
        [JsonProperty("cop")]
        public long? Cop { get; set; }

        /// <summary>
        /// سهم مالیات بر ارزش افزوده از پرداخت
        /// </summary>
        [JsonProperty("vop")]
        public long? Vop { get; set; }

        /// <summary>
        /// شناسه یکتای ثبت قرارداد حق العمل کاری
        /// </summary>
        [JsonProperty("bsrn")]
        public string Bsrn { get; set; }

        /// <summary>
        /// مبلغ کل کالا/خدمت
        /// </summary>
        [JsonProperty("tsstam")]
        public long Tsstam { get; set; }
    }
}

