using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Macna.BillInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد پیگیری ارسالی از سمت بانک.	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:8)=>1194;")]
        public int Trace { get; set; }

        /// <summary>
        /// تاریخ فراخوانی وب سرویس	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114;NumericString=>1194;PDateTime(yyyyMMdd)=>1207")]
        public string RequestDate { get; set; }

        /// <summary>
        /// کد درخواست				
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:1)=>1114;")]
        public string FunctionCode { get; set; }

        /// <summary>
        /// دوره صورت حساب	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:4)=>1194;")]
        public int BillingPeriod { get; set; }

        /// <summary>
        /// کد مکنا دریافت شده از مرکز مکنا			
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(13:13)=>1194;")]
        public long MacnaCode { get; set; }

        /// <summary>
        /// شماره کارت	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:19)=>1114;NumericString=>1194;")]
        public string Pan { get; set; }

        /// <summary>
        /// تاریخ صورت حساب	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114;NumericString=>1194;PDateTime(yyyyMMdd)=>1207")]
        public string BillDate { get; set; }

        /// <summary>
        /// مهلت پرداخت	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114;NumericString=>1194;PDateTime(yyyyMMdd)=>1207")]
        public string PaymentDue { get; set; }

        /// <summary>
        /// حداقل مبلغ قابل پرداخت	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long MinimumPayment { get; set; }

        /// <summary>
        /// اعتبار استفاده شده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long UsedCredit { get; set; }

        /// <summary>
        /// حد اعتبار	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long LineOfCredit { get; set; }

        /// <summary>
        /// بدهی بابت خريد	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitPurchase { get; set; }

        /// <summary>
        /// بدهی بابت سود	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitInterest { get; set; }

        /// <summary>
        /// بدهی بابت وجه التزام	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitPenalty { get; set; }

        /// <summary>
        /// بدهی بابت هزينه	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitCharge { get; set; }

        /// <summary>
        /// بدهی بابت کارمزد	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitFee { get; set; }

        /// <summary>
        /// پرداخت بابت خريد	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long PaidPurchase { get; set; }

        /// <summary>
        /// پرداخت بابت سود	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long PaidInterest { get; set; }

        /// <summary>
        /// پرداخت بابت وجه التزام	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long PaidPenalty { get; set; }

        /// <summary>
        /// پرداخت بابت هزينه	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long PaidCharge { get; set; }

        /// <summary>
        /// پرداخت بابت کارمزد	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long PaidFee { get; set; }

        /// <summary>
        /// جمع تخفیف دوره	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long Discount { get; set; }

        /// <summary>
        /// تعداد تراکنش های دوره	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:9)=>1194;")]
        public int TransactionsCount { get; set; }

        /// <summary>
        /// 	جمع خريدهاي دوره	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long TotalPurchase { get; set; }

        /// <summary>
        /// 	بدهی سررسيد گذشته	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitSuspended { get; set; }

        /// <summary>
        /// 	بدهی معوق	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitPostponed { get; set; }

        /// <summary>
        /// 	بدهی مشکوک الوصول	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194;")]
        public long DebitDoubtful { get; set; }

        /// <summary>
        /// مدت باز پرداخت تسهيلات		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:4)=>1194;")]
        public int RefundPeriod { get; set; }
    }
}
