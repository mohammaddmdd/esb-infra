using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.In.Ach.TransferPayaFromBranch.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecieverFullName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string TransactionDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SrcComment { get; set; }

        private string _detailType;

        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(_detailType, out var detailType) ? ((int)detailType).ToString() : "";
            set => _detailType = value;
        }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestComment { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DestNationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PhoneNumber { get; set; }

        public string MobileNumber { get; set; }

        public string Address { get; set; }

        public string Email { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShahabCode { get; set; }

        public string DestShahabCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PostalCode { get; set; }

        public string DestPostalCode { get; set; }

        public bool Reversible { get; set; } = true;

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SrcBranchCode { get; set; }

        public string DestBranchCode { get; set; }

        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FullName { get; set; }

        public string TransactionBillNumber { get; set; } = "";

        public string SenderReturnDepositNumber { get; set; } = "";

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNumber { get; set; } = "";

        public string CommissionDepositNumber { get; set; }

        public string DestBankCode
        {
            get
            {
                return DestinationIban.ToUpper().Replace("IR", "").Substring(3, 2);
            }
        }

        public string SourceTMBillNumber { get; set; } = "";

        public string SentToCentralBankIban { get; set; }

        public string TransactionChannelType { get; set; } = "INTERNET";

        public bool IsFromBox { get; set; }

        public bool? IsGroupCT { get; set; }

        public string PersonnelCode { get; set; }

        public string UserName { get; set; }

        public string SrcDepositName { get; set; }

        public string ProductTypeCode { get; set; }

        public string ConfirmerToken { get; set; }

        public List<Detail> ItemUserMetaData { get; set; }

        public List<Detail> SystemMetaData { get; set; }

        public int? DiscountPercent { get; set; }

        public string CreditorBIC { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionType { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public enum DetailTypeEnum
    {
        [Description("واریز حقوق")] POSA = 1,
        [Description("امور بیمه خدمات")] IOSP = 2,
        [Description("امور درمانی")] HIPA = 3,
        [Description("امور سرمایه گذاری و بورس")] ISAP = 4,
        [Description("امور ارزی")] FXAP = 5,
        [Description("تادیه دیون")] DRPA = 6,
        [Description("امور بازنشستگی")] RTAP = 7,
        [Description("معاملات")] MPTP = 8,
        [Description("معاملات اموال غیرمنقول")] IMPT = 9,
        [Description("مدیریت نقدینگی")] LMAP = 10,
        [Description("عوارض گمرکی")] CDAP = 11,
        [Description("تسویه مالیاتی")] TCAP = 12,
        [Description("سایر خدمات دولتی")] GEAC = 13,
        [Description("بازپرداخت تسهیلات")] LRPA = 14,
        [Description("تودیع وثیقه")] CCPA = 15,
        [Description("هزینه عمومی و امور روزمره")] GPAC = 16,
        [Description("کمکهای نقدی و خیریه")] CPAC = 17,
        [Description("خرید کالا")] GPPC = 18,
        [Description("خرید خدمات")] SPAC = 19
    }
}
