using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels
{
    public class InheritanceInfoInputRequest
    {
        /// <summary>
        /// نام وارث
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string HeirName { get; set; }

        /// <summary>
        /// نام خانوادگی وارث
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string HeirFamily { get; set; }

        /// <summary>
        /// کدملی / شماره اتباع وارث
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string HeirNationalId { get; set; }

        /// <summary>
        /// نوع شخص وارث
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int HeirPersonType { get; set; }

        /// <summary>
        /// نوع وارثت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int InheritanceType { get; set; }

        /// <summary>
        /// طبقه وارثت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int InheritanceLevel { get; set; }

        /// <summary>
        /// نسبت وارث با متوفی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string InheritanceRelation { get; set; }

        /// <summary>
        /// میزان سهم وارث به درصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal InheritancePercent { get; set; }

        /// <summary>
        /// نام بانک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string BankName { get; set; }

        /// <summary>
        /// کد بانک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string BankCode { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string BankBranchCode { get; set; }

        /// <summary>
        /// نام شعبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string BankBranchName { get; set; }

        /// <summary>
        /// شماره حساب
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string AccountNumber { get; set; }

        /// <summary>
        /// مبلغ اصل سپرده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal MainBalance { get; set; }

        /// <summary>
        /// مبلغ سود سپرده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Profit { get; set; }

        /// <summary>
        /// مبلغ کل سپرده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Total { get; set; }

        /// <summary>
        /// نرخ مالیات
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal TaxRate { get; set; }

        /// <summary>
        /// مبلغ مالیات
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Tax { get; set; }

        /// <summary>
        /// شماره حساب پرداختی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PayAccount { get; set; }

        /// <summary>
        /// مبلغ پرداختی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal PayPrice { get; set; }

        /// <summary>
        /// تاریخ پرداختی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
        public string PayDate { get; set; }

        /// <summary>
        /// نوع ارز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CurrencyCode { get; set; }
    }

    public class InheritanceInfoOutputRequest
    {
        [JsonProperty("heirName")]
        public string HeirName { get; set; }

        [JsonProperty("heirFamily")]
        public string HeirFamily { get; set; }

        [JsonProperty("heirNationalId")]
        public string HeirNationalId { get; set; }

        [JsonProperty("heirPersonType")]
        public int HeirPersonType { get; set; }

        [JsonProperty("inheritanceType")]
        public int InheritanceType { get; set; }

        [JsonProperty("inheritanceLevel")]
        public int InheritanceLevel { get; set; }

        [JsonProperty("inheritanceRelation")]
        public string InheritanceRelation { get; set; }

        [JsonProperty("inheritancePercent")]
        public decimal InheritancePercent { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("bankBranchCode")]
        public string BankBranchCode { get; set; }

        [JsonProperty("bankBranchName")]
        public string BankBranchName { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("mainBalance")]
        public decimal MainBalance { get; set; }

        [JsonProperty("profit")]
        public decimal Profit { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }

        [JsonProperty("taxRate")]
        public decimal TaxRate { get; set; }

        [JsonProperty("tax")]
        public decimal Tax { get; set; }

        [JsonProperty("payAccount")]
        public string PayAccount { get; set; }

        [JsonProperty("PayPrice")]
        public decimal PayPrice { get; set; }

        [JsonProperty("payDate")]
        public string PayDate { get; set; }

        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        public static InheritanceInfoOutputRequest Create(InheritanceInfoInputRequest inheritance)
        {
            if(inheritance is null)
                return null;

            return new InheritanceInfoOutputRequest
            {
                Tax = inheritance.Tax,
                HeirName = inheritance.HeirName,
                Total = inheritance.Total,
                HeirFamily = inheritance.HeirFamily,
                Profit = inheritance.Profit,
                TaxRate = inheritance.TaxRate,
                PayDate = inheritance.PayDate,
                PayPrice = inheritance.PayPrice,
                HeirNationalId = inheritance.HeirNationalId,
                PayAccount = inheritance.PayAccount,
                HeirPersonType = inheritance.HeirPersonType, 
                MainBalance = inheritance.MainBalance,
                CurrencyCode = inheritance.CurrencyCode,
                AccountNumber = inheritance.AccountNumber,
            };
        }
    }
}
