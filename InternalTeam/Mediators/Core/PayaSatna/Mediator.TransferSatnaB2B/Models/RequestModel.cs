using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace Mediator.TransferSatnaB2B.Models
{
    public class InputRequestModel
    {
        [JsonPropertyName("TRANSACTION_ID")]
        [JsonProperty(Required = Required.Always)]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }
       
        [JsonPropertyName("SOURCE_DEPOSIT_NUMBER")]
        [JsonProperty(Required = Required.Always)]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MoneySourceAccount { get; set; }
        
        [JsonPropertyName("AMOUNT")]
        [JsonProperty(Required = Required.Always)]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Amount { get; set; }
       
        [JsonProperty("DESTIONATION_BANK_CODE",Required = Required.Always)]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestBankCode { get; set; }

        private string detailType;
        [JsonProperty("DETAIL_TYPE", Required = Required.Always)]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MessageCode
        {
            get => Enum.TryParse<DetailTypeEnumNew>(detailType, out var _detailType) ? _detailType.ToString() : "GPAC";
            set => detailType = value;
        }

        [JsonPropertyName("DESCRIPTION")]
        [JsonProperty(Required = Required.Always)]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Detail { get; set; }
       
        [JsonPropertyName("CODE_DETAIL")]
        public string CodeDetail { get; set; }

        [JsonPropertyName("CURRENCY")]
        public string Currency { get; set; }
        
        [JsonPropertyName("TRANSACTION_CHANNEL_TYPE")]
        [Newtonsoft.Json.JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public TransactionChannelType TransactionChannelType { get; set; }

        public bool Reversible { get; set; } = false;
        public List<Detail> SystemMetaData { get; set; }

    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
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
}
