using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه یکتای درخواست سپرده وکالتی
        /// </summary>
        public long? UniqueNumber { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "IsIBAN=>1194")]
        public string Iban { get; set; }

        /// <summary>
        /// کد ملی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string NationalCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputDateRange CreateDateRange { get; set; }

        /// <summary>
        /// شماره صفحه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public int PageNumber { get; set; }

        /// <summary>
        /// تعداد در صفحه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::2500)=>1194")]
        public int PageSize { get; set; }
    }
}