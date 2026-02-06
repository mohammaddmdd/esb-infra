using Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره سپرده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        /// <summary>
        /// تعداد برگه چک های درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string PageCount { get; set; }

        /// <summary>
        /// نوع دسته چک
        /// </summary>
        public string ChequeBookTypeCode { get; set; }

        /// <summary>
        /// کد بانک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string BankCode { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string BranchCode { get; set; }

        /// <summary>
        /// ارز
        /// </summary>
        public string CurrencySwiftCode { get; set; }

        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Iban { get; set; }

        /// <summary>
        /// شماره مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }

        /// <summary>
        /// لیست صاحبان سپرده و امضا
        /// </summary>
        public InputDepositOwnerAndSigner DepositOwnerAndSigner { get; set; }

        public string MainCustomerPostalCode { get; set; }
    }
}