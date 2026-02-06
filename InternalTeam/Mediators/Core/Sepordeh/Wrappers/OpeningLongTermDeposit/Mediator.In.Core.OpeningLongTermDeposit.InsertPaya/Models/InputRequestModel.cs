using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.ComponentModel;

namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        private string detailType;

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        public string DestinationIban { get; set; } 

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFullName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }//اجباری باشه ؟ 

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        //[JsonProperty(Required = Required.Always)]
        public bool? IsAutoVerify { get; set; } = false;

        public string SrcComment { get; set; }

        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
            set => detailType = value;
        }

        public string DestComment { get; set; }

        public string TransactionBillNumber { get; set; } = "";

        public string SenderReturnDepositNumber { get; set; } = "";

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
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

        public string FullName { get; set; }

        public string TransactionChannelType { get; set; }

        public bool IsFromBox { get; set; }

        public bool? IsGroupCT { get; set; }

        public string UserId { get; set; }

        public List<Detail> ItemUserMetaData { get; set; }

        public List<Detail> SystemMetaData { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DeposType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }

        public string SignValidationStartDate { get; set; }

        public string SignValidationEndDate { get; set; }

        public string RelationValidationStartDate { get; set; }

        public string RelationValidationEndDate { get; set; }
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

