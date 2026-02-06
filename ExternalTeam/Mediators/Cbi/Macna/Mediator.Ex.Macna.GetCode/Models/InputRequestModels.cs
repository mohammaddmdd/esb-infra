using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Macna.GetCode.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسالی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:8)=>1194")]
        public int Trace { get; set; }


        [Description("نام")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:33)=>1114")]
        public string FirstName { get; set; }

        [Description("نام خانوادگی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:33)=>1114")]
        public string LastName { get; set; }

        [Description("نام پدر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:33)=>1114")]
        public string FatherName { get; set; }

        [Description("کد ملی/شناسه ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:10)=>1114")]
        public string NationalCode { get; set; }

        [Description("جنسیت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:1)=>1114")]
        public string Sex { get; set; }
        
        [Description("شماره شناسنامه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:12)=>1194")]
        public string BirthCertificate { get; set; }
         
        [Description("کد شهر محل تولد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(3:3)=>1114")]
        public string BirthCity { get; set; }
        
        [Description("کد شهر محل صدور")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(3:3)=>1114")]
        public string BirthIssueCity { get; set; }

        [Description("تاریخ تولد شمسی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string BirthDate { get; set; }

        [Description("نوع کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int CardType { get; set; }

        [Description("مبلغ اعتبار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194")]
        public long RequestedCredit { get; set; }

        [Description("کد شعبه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:10)=>1114")]
        public string BranchCode { get; set; }

        [Description("کد پستی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:10)=>1114")]
        public string PostalCode { get; set; }

        [Description("شماره سریال شناسنامه")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(:25)=>1114")]
        public string BirthCertificateSerial { get; set; }

        [Description("شماره سری شناسنامه")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:25)=>1114")]
        public string BirthCertificateSerie { get; set; }

        [Description("شماره گذرنامه")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:25)=>1114")]
        public string Passport { get; set; }

        [Description("شماره گواهینامه")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(:25)=>1114")]
        public string DrivingLicence { get; set; }
    }
}
