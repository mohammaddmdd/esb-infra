using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Sayah.ChangeAccount.Models
{
    public class InputRequest
    {
        [Description("کد بانک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string BankCode { get; set; }

        [Description("کد شعبه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ShobeCode { get; set; }

        [Description("شماره شبا")]
        public string ShebaId { get; set; }

        [Description("کد حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string AccountCode { get; set; }

        [Description("ماهیت حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string AccountNature { get; set; }

        [Description("نوع حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string AccountType { get; set; }

        [Description("کد ارز")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ArzCode { get; set; }

        [Description("وضعیت حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string AccountState { get; set; }

        [Description("تاریخ افتتاح حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;PDateTime(yyyyMMdd)=>1207")]
        public string OpenDate { get; set; }

        [Description("نوع سپرده	")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string DepositType { get; set; }

        [Description("تاریخ تغییر وضعیت")]
        [JsonProperty(Required = Required.Always)]
        public string ChangeDate { get; set; }

        [Description("شماره پیگیری حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string FollowCode { get; set; }

        [Description("نوع وسیله برداشت از حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string WithdrawalDeviceType { get; set; }

        [Description("شماره سيستم سمات")]      
        public string SamatId { get; set; }      
    }
}
