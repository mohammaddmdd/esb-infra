using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Hovita.Barat.EndorsementRequest.Models
{
    public class InputRequest
    {
        [Description("شماره/ شناسه ملی دارنده برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerNationalNumber { get; set; }

        [Description("فلگ بررسی اینکه دارنده برات دارای کد ثنا هست یا خیر")]
        [JsonProperty(Required = Required.Always)]
        public bool OwnerSanaCheck { get; set; }

        [Description("شماره تلفن/همراه دارنده برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerCellPhone { get; set; }

        [Description("شماره شبای دارنده برات ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerAccountNumber { get; set; }

        [Description("محل اقامت دارنده برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:200)=>1114;")]
        public string OwnerAddress { get; set; }

        [Description("نوع شخص دارنده جدید برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientType { get; set; }

        [Description("شماره ملی دارنده جدید برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientNationalNumber { get; set; }

        [Description("شماره تلفن/همراه دارنده جدید برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientCellphone { get; set; }

        [Description("نام کامل دارنده جدید برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientFullName { get; set; }

        //[Description("شماره شبا براتگیر")]
        //public string RecipientAccountNumber { get; set; }

        //[Description("کد شهاب دارنده جدید برات ")]
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:16)=>1114;")]
        //public string RecipientShahabId { get; set; }

        //[Description("تاريخ تولد)براي شخي حقيقي( ي تاريخ ثبت)براي شخص حقوقي(دارنده جديد برات به فرمت YYYYMMDD")]
        //[JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyyMMdd)=>1207")]
        //public string RecipientBirthDate { get; set; }

        //[Description("YYYYMMDD تاریخ صدور شناسنامه/تاریخ ثبت با فرمت ")]
        //[JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyyMMdd)=>1207")]
        //public string RecipientRegistrationDate { get; set; }

        //[Description("شماره شناسنامه برای شخص حقيقي - شماره ثبت برای شخص حقوقي دارنده جديد برات")]
        //public string RecipientIdNumber { get; set; }

        //[Description("كد شهر محل تولد برای شخص حقيقي كد شهر محل ثبت برای شخص حقوقي")]
        //public int? RecipientBirthCityCode { get; set; }

        //[Description("كد شهر محل صدور شناسنامه برای شخص حقيقي كد شهر محل ثبت برای شخص حقوقي")]
        //public int? RecipientRegistrationCityCode { get; set; }

        //[Description("كد پستي دارنده جديد برات")]
        //public string RecipientPostalCode { get; set; }

        //[Description("جنسیت")]
        //public string RecipientGender { get; set; }

        [Description("محل پرداخت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:200)=>1114;")]
        public string PaymentPlace { get; set; }

        [Description("مبلغ ظهرنویسی")]
        public long? Amount { get; set; }

        [Description("توضیحات")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:200)=>1114;")]
        public string Description { get; set; }

        [Description("شناسه یکتای برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DraftId { get; set; }

        [Description("شناسه اختصاصی ظهرنویسی بخشی")]
        public string EndorsementSerialnumber { get; set; }

        [Description("شناسه دريافت شده از بانك مركزي؛ به ازاي براتهاي سپامي اين شناسه اجباري است")]
        public long? SepamTransferCode { get; set; }

        [Description("نوع انتقال")]
        public string SepamTransferType { get; set; }

        [Description("رشته ی شامل اطلاعات کارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }


    }

}
