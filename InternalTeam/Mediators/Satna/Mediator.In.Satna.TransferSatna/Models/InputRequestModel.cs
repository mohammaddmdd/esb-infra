using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.In.Satna.TransferSatna.Models
{
    public class TransferSatnaRequest
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public TransactionChannelType? TransactionChannelType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        public string DestionationDepNum { get; set; }
        public string DestinationDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecieverName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecieverLastname { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }
        public string CommissionDepositNumber { get; set; }

        private string detailType;

        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnumNew>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
            set => detailType = value;
        }




        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }


        public string DestBankCode
        {
            get
            {
                return DestionationDepNum.Substring(5, 2);
            }
        }

        public bool? IsAutoVerify { get; set; }
        public bool? AutoConfirmRequest { get; set; }
        public bool Reversible { get; set; } = true;
        public string TransactionBillNumber { get; set; }
        public string SenderReturnDepositNumber { get; set; } = "";
        public string SenderCustomerNumber { get; set; } = "";
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        public string SentToCentralBankIban { get; set; }
        public string SenderShahabCode { get; set; }
        public string SenderPostalCode { get; set; }
        public string SenderNationalCode { get; set; }
        public string SenderNameOrCompanyType { get; set; }
        public string SenderFamilyNameOrCompanyName { get; set; }
        public bool IsFromBox { get; set; }
        public string AsyncTrackerId { get; set; }
        public string SourceTMBillNumber { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public List<Detail> ItemUserMetaData { get; set; }
        public string Wallet { get; set; }
        public string GuildCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DiscountPercent { get; set; }

    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public enum DetailTypeEnumNew
    {
        [Description("واریز حقوق")]
        POSA = 1,
        [Description("امور بیمه خدمات")]
        IOSP = 2,
        [Description("امور درمانی")]
        HIPA = 3,
        [Description("امور سرمایه گذاری و بورس")]
        ISAP = 4,
        [Description("امور ارزی")]
        FXAP = 5,
        [Description("تادیه دیون")]
        DRPA = 6,
        [Description("امور بازنشستگی")]
        RTAP = 7,
        [Description("معاملات")]
        MPTP = 8,
        [Description("معاملات اموال غیرمنقول")]
        IMPT = 9,
        [Description("مدیریت نقدینگی")]
        LMAP = 10,
        [Description("عوارض گمرکی")]
        CDAP = 11,
        [Description("تسویه مالیاتی")]
        TCAP = 12,
        [Description("سایر خدمات دولتی")]
        GEAC = 13,
        [Description("بازپرداخت تسهیلات")]
        LRPA = 14,
        [Description("تودیع وثیقه")]
        CCPA = 15,
        [Description("هزینه عمومی و امور روزمره")]
        GPAC = 16,
        [Description("کمکهای نقدی و خیریه")]
        CPAC = 17,
        [Description("خرید کالا")]
        GPPC = 18,
        [Description("خرید خدمات")]
        SPAC = 19
    }

    public enum TransactionChannelType
    {
        //شعبه
        TELLER = 01,
        //اینترنت بانک
        INTERNET = 02,
        //همراه بانک
        MOBILE = 03,
        //تلفن بانک
        TELEPHONE = 04,
        //هم بانک
        Hambank = 05,
        //خودپرداز
        ATM = 06,
    }

}

